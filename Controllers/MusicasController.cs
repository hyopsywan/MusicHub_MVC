using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using MusicHub_MVC.Data;
using MusicHub_MVC.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using MusicHub_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace MusicHub_MVC.Controllers
{
    [Authorize]
    public class MusicasController : Controller
    {
        private readonly AppDbContext _context;

        private readonly IWebHostEnvironment _environment;

        public MusicasController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // ! TODO: FAZER ISSO AQUI
        [HttpGet]
        public async Task<IActionResult> Criar()
        {
            return View(new CadastrarMusicaViewModel());
        }


        [HttpPost]
        public async Task<IActionResult> Criar(CadastrarMusicaViewModel vm)
        {
            bool musicaExiste = await _context.Musica.AnyAsync(m =>
                m.NomeMusica == vm.NomeMusica &&
                m.IdArtistaNavigation.NomeArtista == vm.NomeArtista
            );

            if (musicaExiste)
            {
                ModelState.AddModelError("NomeMusica", "Essa música já está cadastrada para esse artista.");
            }

            if (vm.Foto != null)
            {
                // obtém a extensão do arquivo e converte para letras minúsculas
                var extensao = Path.GetExtension(vm.Foto.FileName).ToLower();

                string[] extensoesPermitidas =
                {
                ".jpg",
                ".jpeg",
                ".png",
                ".webp"
                };

                // chechando se a extensao q foi mandada nao esta contida na nossas extensoes permitidas se estiver contida ou seja permitida, nao cai nesse if!!
                if (!extensoesPermitidas.Contains(extensao))
                {
                    ModelState.AddModelError("Foto", "Formato de imagem inválido");
                }
            }

            if (!ModelState.IsValid) return View(vm);

            var artista = await _context.Artista.FirstOrDefaultAsync(a => a.NomeArtista == vm.NomeArtista);

            if (artista is null)
            {
                Artista novoArtista = new Artista
                {
                    NomeArtista = vm.NomeArtista
                };
                _context.Artista.Add(novoArtista);
                await _context.SaveChangesAsync();
                artista = novoArtista;
            }



            var album = await _context.Album.FirstOrDefaultAsync(al =>
            al.NomeAlbum == vm.NomeAlbum &&
            al.IdArtista == artista.IdArtista);

            if (album is null)
            {
                album = new Album
                {
                    IdArtista = artista.IdArtista,
                    NomeAlbum = vm.NomeAlbum,
                    CapaAlbum = vm.CaminhoFoto,
                    DataLancamento = vm.DataLancamento.HasValue ? DateOnly.FromDateTime(vm.DataLancamento.Value) : null
                };
                _context.Album.Add(album);
            }
            else if (vm.CaminhoFoto != null)
            {
                // Atualiza a capa se o álbum já existir.
                album.CapaAlbum = vm.CaminhoFoto;
            }
            await _context.SaveChangesAsync();


            Musica musicaNova = new Musica
            {
                NomeMusica = vm.NomeMusica,
                Descricao = vm.Descricao,
                DataLancamento = vm.DataLancamento.HasValue ? DateOnly.FromDateTime(vm.DataLancamento.Value) : null,
                IdArtista = artista.IdArtista,
                IdAlbum = album?.IdAlbum

            };
            
            if (vm.Foto != null)
            {
                //o primeiro paramentro entra na wwwroot, depois cria uma pasta "imgs" e dps uma "usuarios
                // wwwroot/imgs/albums  
                var pasta = Path.Combine(_environment.WebRootPath, "imgs", "albums");

                Directory.CreateDirectory(pasta);

                var extensao = Path.GetExtension(vm.Foto.FileName).ToLower();

                // esse guid ai gera uns numero aleatorio e dps coloca o .png ou .jpeg, depende da extensao (CONCATENACAO)
                var nomeArquivo = Guid.NewGuid().ToString() + extensao;

                // Monta o caminho completo 
                var caminho = Path.Combine(pasta, nomeArquivo);

                // salva imagem
                // FileStream(): classe utulizada para realizar operações de leitura e escrita em arquivos
                // FileMode.Create: cria um novo arquivo    ou sobresecreve um arquivo existente
                using (var stream = new FileStream(caminho, FileMode.Create))
                {
                    // CopyToAsync(stream): copia o conteúdo da foto que o usuário enviou(vm.Foto) enviando para o arquivo.
                    await vm.Foto.CopyToAsync(stream);
                }


                // envia pro objeto usuario criado la em cima, aonde ta localizado o caminho da foto
                album.CapaAlbum = "/imgs/albums/" + nomeArquivo;
            }


            await _context.Musica.AddAsync(musicaNova);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Música cadastrada com sucesso";

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Exibir(int id)
        {
            var musica = await BuscarMusicaCompleta(id);
            if (musica == null) return NotFound();

            // isso serve exibir a musica e suas informacoes
            var vm = new ExibirMusicaViewModel
            {
                Musica = musica,
                IdMusica = musica.IdMusica
            };

            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> Avaliar(ExibirMusicaViewModel model)
        {
            var idOuvinteLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var ouvinteExiste = await _context.Ouvinte
                .AnyAsync(o => o.IdOuvinte == idOuvinteLogado);

            if (!ouvinteExiste)
            {
                return NotFound("O ouvinte não existe.");
            }

            // Verifica se os dados enviados são válidos.
            if (!ModelState.IsValid)
            {
                model.Musica = await BuscarMusicaCompleta(model.IdMusica);

                if (model.Musica == null)
                    return NotFound();

                ViewBag.AbrirModal = true;

                return View("Exibir", model);
            }

            // Procura uma avaliação do mesmo usuário para a mesma música.
            var avaliacaoExiste = await _context.Avaliacao
                .FirstOrDefaultAsync(a =>
                    a.IdMusica == model.IdMusica &&
                    a.IdOuvinte == idOuvinteLogado);

            if (avaliacaoExiste != null)
            {
                // Atualiza a avaliação existente.
                avaliacaoExiste.Nota = model.Nota;
                avaliacaoExiste.Comentario = model.Comentario;
            }
            else
            {
                // Cria uma nova avaliação.
                var novaAvaliacao = new Avaliacao
                {
                    IdMusica = model.IdMusica,
                    IdOuvinte = idOuvinteLogado,
                    Nota = model.Nota,
                    Comentario = model.Comentario
                };

                _context.Avaliacao.Add(novaAvaliacao);
            }

            await _context.SaveChangesAsync();

            TempData["MensagemSucesso"] = "Sua avaliação foi enviada com sucesso!";

            return RedirectToAction("Exibir", new { id = model.IdMusica });
        }




        // criei essa funcao para nao ter q ficar toda hora buscando a musica completa 
        private async Task<Musica?> BuscarMusicaCompleta(int id)
        {
            return await _context.Musica
                .Include(m => m.IdArtistaNavigation)
                .Include(m => m.IdAlbumNavigation)
                .Include(m => m.Avaliacao)      // Traz as avaliações da música
                        .ThenInclude(o => o.IdOuvinteNavigation) // Traz o Usuario para pegar o NomeUsuario
                            .ThenInclude(a => a.IdOuvinteNavigation)    // pega o NomeUsuario do Ouvinte que fez a avaliação
                .FirstOrDefaultAsync(m => m.IdMusica == id);
        }


    }
}