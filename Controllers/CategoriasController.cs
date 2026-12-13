using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub_MVC.Data;

namespace MusicHub_MVC.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly AppDbContext _db;

        public CategoriasController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Categorias/Detalhes/11
        public async Task<IActionResult> Detalhes(int id)
        {
            var categoria = await _db.Categoria
                .Include(c => c.IdMusica)
                    .ThenInclude(m => m.IdArtistaNavigation)
                .Include(c => c.IdMusica)
                    .ThenInclude(m => m.IdAlbumNavigation)
                .FirstOrDefaultAsync(c => c.IdCategoria == id);

            if (categoria == null)
                return NotFound();

            return View(categoria);
        }
    }
}