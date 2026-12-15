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
using Microsoft.VisualBasic;
using System.Globalization;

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

        [HttpGet]
        public async Task<IActionResult> Criar()
        {
            return View(new CadastrarMusicaViewModel());
        }

        public async Task<IActionResult> Cancelar()
        {
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Criar(CadastrarMusicaViewModel vm)
        {
            // variavelzinha pra ver se o artista ja tem essa musica com o mesmo nome se tiver cai no model state abaixo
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

            // checa se a foto chegou certa ou nao se nao chegar ele exibe so a extensao errada

            //  Formata para Title Case ("passIonFruit" -> "Passionfruit", "DrAkE" -> "Drake")
            // aq usa uma função do c# para nao comparar o nome das musicas, artistas e album e nao deixar ficar igual o erro de cima e ter musicas igual soq escrito diferente
            var textInfo = new CultureInfo("pt-BR", false).TextInfo;
            string nomeMusicaFormatado = textInfo.ToTitleCase(vm.NomeMusica.Trim().ToLower());
            string nomeAlbumFormatado = textInfo.ToTitleCase(vm.NomeAlbum.Trim().ToLower());

            // O artista precisa já existir: IdArtista é o IdUsuario de uma conta,
            // então não dá para criar um artista só com o nome.
            var artista = await _context.Artista.FirstOrDefaultAsync(a => a.NomeArtista == vm.NomeArtista.Trim());
            if (artista is null)
            {
                ModelState.AddModelError("NomeArtista", "Artista não cadastrado.");
                return View(vm);
            }


            // checa se tem algum album com esse nome e se ele é de algum artista, se nao existir ele cria o album e ja vincula pro artista
            var album = await _context.Album.FirstOrDefaultAsync(al =>
            al.NomeAlbum == vm.NomeAlbum &&
            al.IdArtista == artista.IdArtista);
            if (album is null)
            {
                album = new Album
                {
                    IdArtista = artista.IdArtista,
                    NomeAlbum = nomeAlbumFormatado,
                    CapaAlbum = vm.CaminhoFoto,
                    DataLancamento = vm.DataLancamento.HasValue ? DateOnly.FromDateTime(vm.DataLancamento.Value) : null

                };
                _context.Album.Add(album);
            }

            await _context.SaveChangesAsync();

            // dps de validar se artista e album existem e se todos tem foto ou nao, aqui cria a musica em si
            Musica musicaNova = new Musica
            {
                NomeMusica = nomeMusicaFormatado,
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
            TempData["MusicaCriadaSucesso"] = "Música cadastrada com sucesso";

            return RedirectToAction("Exibir", "Musicas", new { id = musicaNova.IdMusica });
        }

        public async Task<IActionResult> Exibir(int id)
        {
            // puxa todos os include do banco q vai mostrar na tela de exibirMusica
            var musica = await BuscarMusicaCompleta(id);
            if (musica == null) return NotFound("Essa musica não existe ou foi removida.");

            var idOuvinteLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // ve no banco se existe alguma curtida
            var curtido = await _context.Favorito.AnyAsync(f =>
                    f.IdMusica == id &&
                    f.IdOuvinte == idOuvinteLogado);

            // conta os like q a musica tem no banco pelo id
            var totalCurtidas = await _context.Favorito.CountAsync(f =>
                    f.IdMusica == id);

            // aqui ele ve quantas estatisticas tem na musica atraves do usaurio ai sim ele consegue exibir la na tela quantas avaliacoes tem, nao ta mt logico mas foi o jeito q eu consegui fazer apaarecer a bomba da quantidade de avaliacao na tela
            var estatistica = await _context.Estatistica.FirstOrDefaultAsync(e => e.IdUsuario == idOuvinteLogado);

            // isso serve exibir a musica e suas informacoes
            var vm = new ExibirMusicaViewModel
            {
                Musica = musica,
                IdMusica = musica.IdMusica,
                // Verifica se o usuário já curtiu.
                UsuarioCurtiu = curtido,

                // Conta quantas curtidas a música possui.
                TotalCurtidas = totalCurtidas,
                Estatistica = estatistica

            };

            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> Avaliar(ExibirMusicaViewModel model)
        {
            var idUsuarioLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var ouvinteExiste = await _context.Ouvinte
                .AnyAsync(o => o.IdOuvinte == idUsuarioLogado);

            if (!ouvinteExiste)
            {
                return NotFound("O ouvinte não existe.");
            }

            // Verifica se os dados enviados são válidos.
            if (!ModelState.IsValid)
            {
                // carrega a musica de fundo
                model.Musica = await BuscarMusicaCompleta(model.IdMusica);
                if (model.Musica == null) return NotFound();

                model.UsuarioCurtiu = await _context.Favorito.AnyAsync(f =>
                    f.IdMusica == model.IdMusica &&
                    f.IdOuvinte == idUsuarioLogado);

                model.TotalCurtidas = await _context.Favorito.CountAsync(f => f.IdMusica == model.IdMusica);
                model.Estatistica = await _context.Estatistica.FirstOrDefaultAsync(e => e.IdUsuario == idUsuarioLogado);

                ViewBag.AbrirModal = true;

                return View("Exibir", model);
            }

            // Procura uma avaliação do mesmo usuário para a mesma música.
            var avaliacaoExiste = await _context.Avaliacao
                .FirstOrDefaultAsync(a =>
                    a.IdMusica == model.IdMusica &&
                    a.IdOuvinte == idUsuarioLogado);

            // dps de procurar ali em cima se existir avaliacao ele so modifica oq ja tem pelo oq foi inserido na vm, caso n tenha ele cria do zero e ja seta no banco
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
                    IdOuvinte = idUsuarioLogado,
                    Nota = model.Nota,
                    Comentario = model.Comentario
                };

                var estatistica = await _context.Estatistica.FirstOrDefaultAsync(e => e.IdUsuario == idUsuarioLogado);
                if (estatistica is null)
                {
                    // Cria uma estatística caso ainda não exista.
                    estatistica = new Estatistica
                    {
                        IdUsuario = idUsuarioLogado,
                        TotalAvaliacoes = 0,
                        TotalReproducoes = 0
                    };

                    _context.Estatistica.Add(estatistica);
                }
                // Incrementa a quantidade de avaliações.
                estatistica.TotalAvaliacoes++;

                _context.Avaliacao.Add(novaAvaliacao);
            }

            await _context.SaveChangesAsync();

            TempData["MensagemSucesso"] = "Sua avaliação foi enviada com sucesso!";

            return RedirectToAction("Exibir", new { id = model.IdMusica });
        }

        [HttpPost]
        public async Task<IActionResult> Curtir(int id)
        {
            var idOuvinteLogado = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            var favoritoExiste = await _context.Favorito
                .FirstOrDefaultAsync(f =>
                    f.IdMusica == id &&
                    f.IdOuvinte == idOuvinteLogado);

            if (favoritoExiste != null)
            {
                _context.Favorito.Remove(favoritoExiste);
            }
            else
            {
                var novoFavorito = new Favorito
                {
                    IdMusica = id,
                    IdOuvinte = idOuvinteLogado,
                    DataFavorito = DateTime.Now
                };

                _context.Favorito.Add(novoFavorito);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Exibir", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Denunciar(
[Bind(Prefix = "Denuncia")] Denuncia denuncia)
        {
            // Verifica se o identificador da avaliação foi informado.
            if (denuncia.ComentarioId <= 0)
            {
                return BadRequest("Avaliação inválida.");
            }

            // Busca a avaliação que o usuário está tentando denunciar.
            var avaliacao = await _context.Avaliacao
                .AsNoTracking()
                .FirstOrDefaultAsync(a =>
                    a.IdAvaliacao == denuncia.ComentarioId);

            if (avaliacao == null)
            {
                return NotFound("A avaliação não existe.");
            }

            // Normaliza os textos recebidos.
            denuncia.Motivo = denuncia.Motivo?.Trim() ?? string.Empty;

            denuncia.Descricao = string.IsNullOrWhiteSpace(denuncia.Descricao)
                ? null
                : denuncia.Descricao.Trim();

            // Define os motivos que o sistema aceita.
            string[] motivosPermitidos =
            {
        "Spam",
        "Ofensa ou assédio",
        "Discurso de ódio",
        "Conteúdo impróprio",
        "Informação falsa",
        "Outro"
    };

            bool motivoPermitido =
                motivosPermitidos.Contains(denuncia.Motivo);

            bool descricaoValida =
                denuncia.Descricao == null ||
                denuncia.Descricao.Length <= 500;

            // Valida os dados também no servidor.
            if (!ModelState.IsValid || !motivoPermitido || !descricaoValida)
            {
                TempData["MensagemErroReportar"] =
                    "Selecione um motivo válido e informe uma descrição de até 500 caracteres.";

                return RedirectToAction(
                    nameof(Exibir),
                    new { id = avaliacao.IdMusica });
            }

            // Obtém o identificador do usuário autenticado.
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(usuarioId))
            {
                return Challenge();
            }

            // Define no servidor os dados que o usuário não pode escolher.
            denuncia.Id = 0;
            denuncia.UsuarioId = usuarioId;
            denuncia.DataDenuncia = DateTime.Now;
            denuncia.Status = "Pendente";

            // Registra a denúncia no banco.
            _context.Denuncia.Add(denuncia);

            await _context.SaveChangesAsync();

            TempData["MensagemSucesso"] =
                "Denúncia enviada com sucesso! Ela será analisada.";

            // Retorna para a música à qual a avaliação pertence.
            return RedirectToAction(
                nameof(Exibir),
                new { id = avaliacao.IdMusica });
        }

        // criei essa funcao para nao ter q ficar toda hora buscando a musica completa 
        private async Task<Musica?> BuscarMusicaCompleta(int id)
        {
            return await _context.Musica
                .Include(m => m.IdArtistaNavigation)
                .Include(m => m.IdAlbumNavigation)
                .Include(m => m.Avaliacao.OrderByDescending(a => a.DataAvaliacao))      // Traz as avaliações da música
                        .ThenInclude(o => o.IdOuvinteNavigation) // Traz o Usuario para pegar o NomeUsuario
                            .ThenInclude(a => a.IdOuvinteNavigation)    // pega o NomeUsuario do Ouvinte que fez a avaliação
                .FirstOrDefaultAsync(m => m.IdMusica == id);
        }


    }
}