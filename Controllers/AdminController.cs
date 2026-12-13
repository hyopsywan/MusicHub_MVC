using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using MusicHub_MVC.Data;
using MusicHub_MVC.Models;
using MusicHub_MVC.ViewModels;

namespace MusicHub_MVC.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<Usuario> _hasher;

        public AdminController(AppDbContext context, IPasswordHasher<Usuario> hasher)
        {
            _context = context;
            _hasher = hasher;
        }

        // Só administradores entram em qualquer tela deste controller
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var temId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id);
            if (!temId || !await _context.Administrador.AnyAsync(a => a.IdAdministrador == id))
            {
                context.Result = RedirectToAction("AcessoNegado", "Login");
                return;
            }
            await next();
        }

        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View(new CadastroAdminViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastrar(CadastroAdminViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var email = model.Email.Trim().ToLowerInvariant();
            bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email == email);

            if (emailExiste)
            {
                ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
                return View(model);
            }

            var usuario = new Usuario
            {
                NomeUsuario = model.NomeUsuario,
                NomeCivil = model.NomeCivil,
                Email = email,
                DataCadastro = DateTime.Now,
                Excluido = false
            };

            usuario.Senha = _hasher.HashPassword(usuario, model.Senha);
            usuario.Administrador = new Administrador();
            _context.Usuario.Add(usuario);
            await _context.SaveChangesAsync();

            TempData["MensagemSucesso"] = "Administrador cadastrado com sucesso!";
            return RedirectToAction(nameof(Usuarios));
        }

        [HttpGet]
        public async Task<IActionResult> Musicas()
        {
            var musicas = await _context.Musica
                .AsNoTracking()
                .Include(m => m.IdArtistaNavigation)
                .Include(m => m.IdAlbumNavigation)
                .Include(m => m.IdCategoria)
                .OrderBy(m => m.NomeMusica)
                .ToListAsync();

            return View("~/Views/Music/listagem-adm-musica.cshtml", musicas);
        }

        // Desativa ou reativa uma conta (nada é apagado do banco)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlternarUsuario(int id)
        {
            // O administrador não pode desativar a própria conta
            if (id.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier))
                return RedirectToAction(nameof(Usuarios));

            var usuario = await _context.Usuario.FindAsync(id);
            if (usuario == null) return NotFound();

            usuario.Excluido = !usuario.Excluido;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Usuarios));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExcluirMusica(int id)
        {
            var musica = await _context.Musica
                .Include(m => m.Avaliacao)
                .Include(m => m.Favorito)
                .Include(m => m.PlaylistMusica)
                .Include(m => m.Reproducao)
                .Include(m => m.IdCategoria)
                .SingleOrDefaultAsync(m => m.IdMusica == id);
            if (musica == null) return NotFound();

            // Apaga primeiro o que depende da música
            _context.Avaliacao.RemoveRange(musica.Avaliacao);
            _context.Favorito.RemoveRange(musica.Favorito);
            _context.PlaylistMusica.RemoveRange(musica.PlaylistMusica);
            _context.Reproducao.RemoveRange(musica.Reproducao);
            musica.IdCategoria.Clear();
            _context.Musica.Remove(musica);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Musicas));
        }

        [HttpGet]
        public async Task<IActionResult> Usuarios()
        {
            // Excluido indica o estado da conta; não significa que o registro saiu do banco.
            // Por isso, a consulta inclui contas ativas e contas excluídas.
            var usuarios = await _context.Usuario
                .AsNoTracking()
                .Include(u => u.Administrador)
                .Include(u => u.Artista)
                .Include(u => u.Ouvinte)
                .OrderBy(u => u.NomeUsuario)
                .ToListAsync();

            return View("~/Views/User/listagem-user.cshtml", usuarios);
        }
    }
}
