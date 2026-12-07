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

namespace MusicHub_MVC.Controllers
{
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
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Criarr()
        {
            return View();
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
            // usar qnd existir login e cadastro
            // var idUsuarioLogado = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Temporário: substituir pelo usuário autenticado futuramente.
            int idUsuarioLogado = 3;

            int idOuvinteLogado = 3;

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