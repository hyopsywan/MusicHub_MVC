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

        public async Task<IActionResult> Exibir(int? id)
        {
            var musica = await _context.Musica
                    .Include(m => m.IdArtistaNavigation) 
                    .FirstOrDefaultAsync(m => m.IdMusica == id);

            if (musica == null) return NotFound();

            return View(musica);
        }

    }
}