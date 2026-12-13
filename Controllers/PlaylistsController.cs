using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub_MVC.Data;
using MusicHub_MVC.Models;
using MusicHub_MVC.Services;
using MusicHub_MVC.ViewModels;

namespace MusicHub_MVC.Controllers;

[Authorize]
public class PlaylistsController(
    AppDbContext context,
    IWebHostEnvironment environment,
    IMusicaCatalogoService musicaCatalogoService) : Controller
{
    private int? ObterIdOuvinteLogado()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idClaim, out var idUsuario) ? idUsuario : null;
    }

    private static PlaylistResumoViewModel MapearResumo(Playlist playlist)
    {
        return new PlaylistResumoViewModel
        {
            IdPlaylist = playlist.IdPlaylist,
            NomePlaylist = playlist.NomePlaylist,
            CapaPlaylist = string.IsNullOrWhiteSpace(playlist.CapaPlaylist)
                ? PlaylistCapaHelper.CapaPadraoUrl
                : playlist.CapaPlaylist,
            Favorita = playlist.Favorita,
            Privada = playlist.Privada,
            DataCriacao = playlist.DataCriacao,
            QuantidadeFaixas = playlist.PlaylistMusica.Count
        };
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var idOuvinte = ObterIdOuvinteLogado();
        if (!idOuvinte.HasValue)
        {
            return Challenge();
        }

        // Suas playlists: mostra públicas e privadas do próprio usuário
        var playlistsDoUsuario = await context.Playlist
            .Include(p => p.PlaylistMusica)
            .Where(p => p.IdOuvinte == idOuvinte.Value)
            .OrderByDescending(p => p.DataCriacao)
            .AsNoTracking()
            .ToListAsync();

        // Vitrines gerais: exibe apenas playlists públicas (!p.Privada)
        var playlistsRecentes = await context.Playlist
            .Include(p => p.PlaylistMusica)
            .Where(p => !p.Privada)
            .OrderByDescending(p => p.DataCriacao)
            .Take(10)
            .AsNoTracking()
            .ToListAsync();

        var playlistsMaisOuvidas = await context.Playlist
            .Include(p => p.PlaylistMusica)
            .Where(p => !p.Privada)
            .OrderByDescending(p => p.PlaylistMusica.Count)
            .ThenByDescending(p => p.Favorita)
            .ThenByDescending(p => p.DataCriacao)
            .Take(10)
            .AsNoTracking()
            .ToListAsync();

        var musicasDisponiveis = await musicaCatalogoService.ListarDisponiveisAsync();

        var viewModel = new PlaylistsIndexViewModel
        {
            SuasPlaylists = playlistsDoUsuario.Select(MapearResumo).ToList(),
            PlaylistsRecentes = playlistsRecentes.Select(MapearResumo).ToList(),
            PlaylistsMaisOuvidas = playlistsMaisOuvidas.Select(MapearResumo).ToList(),
            MusicasDisponiveis = musicasDisponiveis
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Detalhes(int id)
    {
        var idOuvinte = ObterIdOuvinteLogado();

        var playlist = await context.Playlist
            .Include(p => p.IdOuvinteNavigation)
                .ThenInclude(o => o.IdOuvinteNavigation)
            .Include(p => p.PlaylistMusica)
                .ThenInclude(pm => pm.IdMusicaNavigation)
                    .ThenInclude(m => m.IdArtistaNavigation)
            .Include(p => p.PlaylistMusica)
                .ThenInclude(pm => pm.IdMusicaNavigation)
                    .ThenInclude(m => m.IdAlbumNavigation)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPlaylist == id);

        if (playlist == null)
        {
            return NotFound();
        }

        if (playlist.Privada && (!idOuvinte.HasValue || playlist.IdOuvinte != idOuvinte.Value))
        {
            TempData["Erro"] = "Esta playlist é privada.";
            return RedirectToAction(nameof(Index));
        }

        return View(playlist);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(CriarPlaylistViewModel model)
    {
        var idOuvinte = ObterIdOuvinteLogado();
        if (!idOuvinte.HasValue)
        {
            return Challenge();
        }

        if (model.Capa is { Length: > 0 } && !PlaylistCapaHelper.ExtensaoValida(model.Capa))
        {
            ModelState.AddModelError(nameof(model.Capa), "Formato de imagem inválido. Utilize .jpg, .jpeg, .png ou .webp.");
        }

        if (!ModelState.IsValid)
        {
            var primeiroErro = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Não foi possível criar a playlist. Verifique os dados informados.";

            TempData["Erro"] = primeiroErro;
            return RedirectToAction(nameof(Index));
        }

        var ouvinteExiste = await context.Ouvinte.AnyAsync(o => o.IdOuvinte == idOuvinte.Value);
        if (!ouvinteExiste)
        {
            var usuarioExiste = await context.Usuario.AnyAsync(u => u.IdUsuario == idOuvinte.Value && !u.Excluido);
            if (!usuarioExiste)
            {
                return Challenge();
            }

            context.Ouvinte.Add(new Ouvinte { IdOuvinte = idOuvinte.Value });
        }

        var caminhoCapa = model.Capa is { Length: > 0 }
            ? await PlaylistCapaHelper.SalvarCapaAsync(model.Capa, environment.WebRootPath)
            : PlaylistCapaHelper.CapaPadraoUrl;

        var novaPlaylist = new Playlist
        {
            NomePlaylist = model.NomePlaylist.Trim(),
            CapaPlaylist = caminhoCapa,
            Favorita = false,
            Privada = model.Privada,
            DataCriacao = DateTime.Now,
            IdOuvinte = idOuvinte.Value
        };

        context.Playlist.Add(novaPlaylist);
        await context.SaveChangesAsync();

        var visibilidadeTexto = novaPlaylist.Privada ? "privada" : "pública";
        TempData["Sucesso"] = $"Playlist {visibilidadeTexto} \"{novaPlaylist.NomePlaylist}\" criada com sucesso!";
        TempData["PlaylistRecemCriadaId"] = novaPlaylist.IdPlaylist;
        TempData["PlaylistRecemCriadaNome"] = novaPlaylist.NomePlaylist;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlterarPrivacidade(int idPlaylist, bool privada)
    {
        var idOuvinte = ObterIdOuvinteLogado();
        if (!idOuvinte.HasValue)
        {
            return Challenge();
        }

        var playlist = await context.Playlist
            .FirstOrDefaultAsync(p => p.IdPlaylist == idPlaylist && p.IdOuvinte == idOuvinte.Value);

        if (playlist == null)
        {
            TempData["Erro"] = "Playlist não encontrada ou sem permissão.";
            return RedirectToAction(nameof(Index));
        }

        playlist.Privada = privada;
        await context.SaveChangesAsync();

        TempData["Sucesso"] = $"A playlist \"{playlist.NomePlaylist}\" agora é {(privada ? "privada" : "pública")}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int idPlaylist)
    {
        var idOuvinte = ObterIdOuvinteLogado();
        if (!idOuvinte.HasValue)
        {
            return Challenge();
        }

        var playlist = await context.Playlist
            .Include(p => p.PlaylistMusica)
            .FirstOrDefaultAsync(p => p.IdPlaylist == idPlaylist && p.IdOuvinte == idOuvinte.Value);

        if (playlist == null)
        {
            TempData["Erro"] = "Playlist não encontrada ou sem permissão para excluir.";
            return RedirectToAction(nameof(Index));
        }

        var nomePlaylist = playlist.NomePlaylist;
        var caminhoCapa = playlist.CapaPlaylist;

        // Remove vinculos dependentes antes de excluir a playlist
        if (playlist.PlaylistMusica.Count > 0)
        {
            context.PlaylistMusica.RemoveRange(playlist.PlaylistMusica);
        }

        context.Playlist.Remove(playlist);
        await context.SaveChangesAsync();

        PlaylistCapaHelper.RemoverCapaSeCustomizada(caminhoCapa, environment.WebRootPath);

        TempData["Sucesso"] = $"Playlist \"{nomePlaylist}\" excluída com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> BuscarMusicas(string? termo = null, int? idPlaylist = null)
    {
        var idOuvinte = ObterIdOuvinteLogado();
        if (!idOuvinte.HasValue)
        {
            return Unauthorized();
        }

        if (idPlaylist.HasValue)
        {
            var playlistDoUsuario = await context.Playlist
                .AnyAsync(p => p.IdPlaylist == idPlaylist.Value && p.IdOuvinte == idOuvinte.Value);

            if (!playlistDoUsuario)
            {
                return Forbid();
            }
        }

        var faixas = await musicaCatalogoService.ListarDisponiveisAsync(termo, idPlaylist);
        return Json(faixas);
    }

    [HttpPost("/Playlists/AdicionarMusica")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarMusica([FromBody] AdicionarFaixaRequest request)
    {
        var idOuvinte = ObterIdOuvinteLogado();
        if (!idOuvinte.HasValue)
        {
            return Unauthorized(new { sucesso = false, mensagem = "Faça login para adicionar faixas." });
        }

        var playlist = await context.Playlist
            .FirstOrDefaultAsync(p => p.IdPlaylist == request.IdPlaylist && p.IdOuvinte == idOuvinte.Value);

        if (playlist == null)
        {
            return NotFound(new { sucesso = false, mensagem = "Playlist não encontrada ou sem permissão." });
        }

        var musicaExiste = await context.Musica
            .AnyAsync(m => m.IdMusica == request.IdMusica);

        if (!musicaExiste)
        {
            return BadRequest(new { sucesso = false, mensagem = "Música não encontrada." });
        }

        var jaExiste = await context.PlaylistMusica
            .AnyAsync(pm => pm.IdPlaylist == request.IdPlaylist && pm.IdMusica == request.IdMusica);

        if (!jaExiste)
        {
            context.PlaylistMusica.Add(new PlaylistMusica
            {
                IdPlaylist = request.IdPlaylist,
                IdMusica = request.IdMusica,
                DataAdicao = DateTime.Now
            });

            await context.SaveChangesAsync();
        }

        return Json(new
        {
            sucesso = true,
            mensagem = $"Faixa adicionada à playlist \"{playlist.NomePlaylist}\".",
            idPlaylist = request.IdPlaylist,
            idMusica = request.IdMusica
        });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }

    public class AdicionarFaixaRequest
    {
        public int IdPlaylist { get; set; }
        public int IdMusica { get; set; }
    }
}