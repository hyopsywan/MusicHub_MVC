using System.Globalization;
using System.Security.Claims;
using System.Text;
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
        [HttpGet]
        public IActionResult CadastrarArtista()
        {
            return View(new CadastroArtistaAdminViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CadastrarArtista(
            CadastroArtistaAdminViewModel model,
            [FromServices] IWebHostEnvironment env)
        {
            if (!ModelState.IsValid)
                return View(model);

            var nomeLimpo = model.NomeArtista.Trim();

            var artistaJaExiste = await _context.Set<Artista>()
                .AnyAsync(a => a.NomeArtista == nomeLimpo);

            if (artistaJaExiste)
            {
                ModelState.AddModelError(nameof(model.NomeArtista), "Já existe um artista cadastrado com esse nome.");
                return View(model);
            }

            var caminhoFoto = await SalvarImagemArtistaAsync(model.Foto, nameof(model.Foto), env.WebRootPath);
            var caminhoBanner = await SalvarImagemArtistaAsync(model.Banner, nameof(model.Banner), env.WebRootPath);

            if (!ModelState.IsValid)
                return View(model);

            var identificadorInterno = Guid.NewGuid().ToString("N");

            var usuario = new Usuario
            {
                NomeUsuario = GerarNomeUsuarioInterno(nomeLimpo, identificadorInterno),
                NomeCivil = nomeLimpo,
                Email = $"artista.{identificadorInterno}@interno.musichub.local",
                CaminhoFotoPerfil = caminhoFoto,
                CaminhoFotoBanner = caminhoBanner,
                Bio = string.IsNullOrWhiteSpace(model.Bio) ? null : model.Bio.Trim(),
                DataCadastro = DateTime.Now,
                Excluido = false,
                Estatistica = new Estatistica
                {
                    TotalReproducoes = 0,
                    TotalAvaliacoes = 0
                }
            };

            var passwordHasher = new PasswordHasher<Usuario>();
            usuario.Senha = passwordHasher.HashPassword(usuario, Guid.NewGuid().ToString("N"));

            var redes = new[] { model.Instagram, model.Spotify, model.YouTube, model.X, model.Facebook }
                .Where(url => !string.IsNullOrWhiteSpace(url))
                .Select(url => url!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(url => new ArtistaRedeSocial { UrlRede = url })
                .ToList();

            usuario.Artista = new Artista
            {
                NomeArtista = nomeLimpo,
                ArtistaRedeSocial = redes
            };

            _context.Add(usuario);
            await _context.SaveChangesAsync();

            return RedirectToAction("Detalhes", "Artistas", new { id = usuario.IdUsuario });
        }

        private async Task<string?> SalvarImagemArtistaAsync(IFormFile? arquivo, string campo, string webRootPath)
        {
            if (arquivo is null || arquivo.Length == 0)
                return null;

            var extensoesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extensao = Path.GetExtension(arquivo.FileName).ToLowerInvariant();

            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError(campo, "Formato inválido. Envie JPG, PNG ou WEBP.");
                return null;
            }

            if (arquivo.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError(campo, "A imagem deve ter no máximo 5 MB.");
                return null;
            }

            var pastaDestino = Path.Combine(webRootPath, "uploads", "artistas");
            Directory.CreateDirectory(pastaDestino);

            var nomeArquivo = $"{Guid.NewGuid():N}{extensao}";
            var caminhoCompleto = Path.Combine(pastaDestino, nomeArquivo);

            await using var stream = new FileStream(caminhoCompleto, FileMode.Create);
            await arquivo.CopyToAsync(stream);

            return $"/uploads/artistas/{nomeArquivo}";
        }

        private static string GerarNomeUsuarioInterno(string nomeArtista, string sufixoGuid)
        {
            var normalizado = nomeArtista.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (var c in normalizado)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && char.IsLetterOrDigit(c))
                    sb.Append(char.ToLowerInvariant(c));
            }

            var baseSlug = sb.Length > 0 ? sb.ToString() : "artista";
            if (baseSlug.Length > 30)
                baseSlug = baseSlug[..30];

            return $"{baseSlug}_{sufixoGuid[..8]}";
        }

        [HttpGet]
        public async Task<IActionResult> EditarArtista(int id)
        {
            var artista = await _context.Set<Artista>()
                .Include(a => a.IdArtistaNavigation)
                .Include(a => a.ArtistaRedeSocial)
                .Include(a => a.Album)
                    .ThenInclude(al => al.Musica)
                .Include(a => a.Musica)
                    .ThenInclude(m => m.IdAlbumNavigation)
                .FirstOrDefaultAsync(a => a.IdArtista == id);

            if (artista is null)
                return NotFound();

            var model = new EditarArtistaAdminViewModel
            {
                IdArtista = artista.IdArtista,
                NomeArtista = artista.NomeArtista,
                Bio = artista.IdArtistaNavigation.Bio,
                CaminhoFotoAtual = artista.IdArtistaNavigation.CaminhoFotoPerfil,
                CaminhoBannerAtual = artista.IdArtistaNavigation.CaminhoFotoBanner,
                Instagram = artista.ArtistaRedeSocial.FirstOrDefault(r => r.UrlRede.Contains("instagram.com", StringComparison.OrdinalIgnoreCase))?.UrlRede,
                Spotify = artista.ArtistaRedeSocial.FirstOrDefault(r => r.UrlRede.Contains("spotify.com", StringComparison.OrdinalIgnoreCase))?.UrlRede,
                YouTube = artista.ArtistaRedeSocial.FirstOrDefault(r => r.UrlRede.Contains("youtube.com", StringComparison.OrdinalIgnoreCase) || r.UrlRede.Contains("youtu.be", StringComparison.OrdinalIgnoreCase))?.UrlRede,
                X = artista.ArtistaRedeSocial.FirstOrDefault(r => r.UrlRede.Contains("x.com", StringComparison.OrdinalIgnoreCase) || r.UrlRede.Contains("twitter.com", StringComparison.OrdinalIgnoreCase))?.UrlRede,
                Facebook = artista.ArtistaRedeSocial.FirstOrDefault(r => r.UrlRede.Contains("facebook.com", StringComparison.OrdinalIgnoreCase))?.UrlRede,
                Albuns = artista.Album
                    .OrderByDescending(al => al.DataLancamento)
                    .Select(al => new AlbumResumoArtistaViewModel
                    {
                        IdAlbum = al.IdAlbum,
                        NomeAlbum = al.NomeAlbum,
                        CapaAlbum = al.CapaAlbum,
                        DataLancamento = al.DataLancamento,
                        QuantidadeFaixas = al.Musica.Count
                    }).ToList(),
                Musicas = artista.Musica
                    .OrderBy(m => m.NomeMusica)
                    .Select(m => new MusicaResumoArtistaViewModel
                    {
                        IdMusica = m.IdMusica,
                        NomeMusica = m.NomeMusica,
                        NomeAlbum = m.IdAlbumNavigation?.NomeAlbum,
                        DuracaoSegundos = m.DuracaoSegundos
                    }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarArtista(
            EditarArtistaAdminViewModel model,
            [FromServices] IWebHostEnvironment env)
        {
            var artista = await _context.Set<Artista>()
                .Include(a => a.IdArtistaNavigation)
                .Include(a => a.ArtistaRedeSocial)
                .FirstOrDefaultAsync(a => a.IdArtista == model.IdArtista);

            if (artista is null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                model.CaminhoFotoAtual = artista.IdArtistaNavigation.CaminhoFotoPerfil;
                model.CaminhoBannerAtual = artista.IdArtistaNavigation.CaminhoFotoBanner;
                return View(model);
            }

            var nomeLimpo = model.NomeArtista.Trim();

            var nomeDuplicado = await _context.Set<Artista>()
                .AnyAsync(a => a.NomeArtista == nomeLimpo && a.IdArtista != model.IdArtista);

            if (nomeDuplicado)
            {
                ModelState.AddModelError(nameof(model.NomeArtista), "Já existe outro artista cadastrado com esse nome.");
                model.CaminhoFotoAtual = artista.IdArtistaNavigation.CaminhoFotoPerfil;
                model.CaminhoBannerAtual = artista.IdArtistaNavigation.CaminhoFotoBanner;
                return View(model);
            }

            var novaFoto = await SalvarImagemArtistaAsync(model.Foto, nameof(model.Foto), env.WebRootPath);
            var novoBanner = await SalvarImagemArtistaAsync(model.Banner, nameof(model.Banner), env.WebRootPath);

            if (!ModelState.IsValid)
            {
                model.CaminhoFotoAtual = artista.IdArtistaNavigation.CaminhoFotoPerfil;
                model.CaminhoBannerAtual = artista.IdArtistaNavigation.CaminhoFotoBanner;
                return View(model);
            }

            artista.NomeArtista = nomeLimpo;
            artista.IdArtistaNavigation.NomeCivil = nomeLimpo;
            artista.IdArtistaNavigation.Bio = string.IsNullOrWhiteSpace(model.Bio) ? null : model.Bio.Trim();

            if (novaFoto is not null)
                artista.IdArtistaNavigation.CaminhoFotoPerfil = novaFoto;

            if (novoBanner is not null)
                artista.IdArtistaNavigation.CaminhoFotoBanner = novoBanner;

            _context.Set<ArtistaRedeSocial>().RemoveRange(artista.ArtistaRedeSocial);

            var novasRedes = new[] { model.Instagram, model.Spotify, model.YouTube, model.X, model.Facebook }
                .Where(url => !string.IsNullOrWhiteSpace(url))
                .Select(url => url!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(url => new ArtistaRedeSocial
                {
                    IdArtista = artista.IdArtista,
                    UrlRede = url
                })
                .ToList();

            foreach (var rede in novasRedes)
                artista.ArtistaRedeSocial.Add(rede);

            await _context.SaveChangesAsync();

            return RedirectToAction("Detalhes", "Artistas", new { id = artista.IdArtista });
        }
    }
}
