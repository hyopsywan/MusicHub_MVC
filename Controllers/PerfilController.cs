using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub_MVC.Data;
using MusicHub_MVC.ViewModels;

namespace MusicHub_MVC.Controllers;

[Authorize]
public class PerfilController(AppDbContext context) : Controller
{
    // Id do usuário logado (claim criada no LoginController). [Authorize] garante que existe.
    private int IdUsuarioLogado => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>/Perfil = meu perfil · /Perfil/Index/5 = perfil de outro usuário.</summary>
    [HttpGet]
    public async Task<IActionResult> Index(int? id)
    {
        var idUsuario = id ?? IdUsuarioLogado;

        var usuario = await context.Usuario.AsNoTracking()
            .Where(u => u.IdUsuario == idUsuario && !u.Excluido)
            .Select(u => new { u.NomeUsuario, u.NomeCivil,u.Localizacao, u.Pronomes, u.Bio, u.CaminhoFotoPerfil, u.CaminhoFotoBanner })
            .SingleOrDefaultAsync();
        if (usuario is null) return NotFound();

        var model = new PerfilViewModel
        {
            IdUsuario = idUsuario,
            NomeUsuario = usuario.NomeUsuario,
            NomeCivil = usuario.NomeCivil,
            Localizacao = usuario.Localizacao,
            Pronomes = usuario.Pronomes,
            Bio = usuario.Bio,
            Foto = usuario.CaminhoFotoPerfil!,
            Banner = usuario.CaminhoFotoBanner!
        };
        // Contadores (IdOuvinte == IdUsuario: PK compartilhada)
        model.Execucoes = await context.Reproducao.CountAsync(r => r.IdOuvinte == idUsuario);
        model.Playlists = await context.Playlist.CountAsync(p => p.IdOuvinte == idUsuario);
        model.Favoritos = await context.Favorito.CountAsync(f => f.IdOuvinte == idUsuario);
        model.Comentarios = await context.Avaliacao.CountAsync(a => a.IdOuvinte == idUsuario && a.Comentario != null);

        // Faixas recentes
        model.FaixasRecentes = await context.Reproducao.AsNoTracking()
            .Where(r => r.IdOuvinte == idUsuario)
            .OrderByDescending(r => r.DataReproducao)
            .Take(11)
            .Select(r => new MusicaItemViewModel
            {
                Titulo = r.IdMusicaNavigation.NomeMusica,
                Artista = r.IdMusicaNavigation.IdArtistaNavigation.NomeArtista,
                Capa = r.IdMusicaNavigation.IdAlbumNavigation != null
                    ? r.IdMusicaNavigation.IdAlbumNavigation.CapaAlbum : null!,
                DuracaoSegundos = r.IdMusicaNavigation.DuracaoSegundos
            })
            .ToListAsync();

        // Playlists favoritas (as privadas só aparecem para o dono)
        var meuPerfil = idUsuario == IdUsuarioLogado;
        var playlists = await context.Playlist.AsNoTracking()
            .Where(p => p.IdOuvinte == idUsuario && p.Favorita && (meuPerfil || !p.Privada))
            .OrderByDescending(p => p.DataCriacao)
            .Take(6)
            .Select(p => new
            {
                p.NomePlaylist,
                p.CapaPlaylist,
                Artistas = p.PlaylistMusica
                    .Select(pm => pm.IdMusicaNavigation.IdArtistaNavigation.NomeArtista)
                    .ToList()
            })
            .ToListAsync();
        model.PlaylistsFavoritas = playlists
            .Select(p => new PlaylistCardViewModel
            {
                Nome = p.NomePlaylist,
                Capa = p.CapaPlaylist,
                Artistas = string.Join(", ", p.Artistas.Distinct())
            })
            .ToList();

        // Artistas mais tocados nos últimos 30 dias
        var desde = DateTime.Now.AddDays(-30);
        var idsTop = await context.Reproducao.AsNoTracking()
            .Where(r => r.IdOuvinte == idUsuario && r.DataReproducao >= desde)
            .GroupBy(r => r.IdMusicaNavigation.IdArtista)
            .OrderByDescending(g => g.Count())
            .Take(6)
            .Select(g => g.Key)
            .ToListAsync();

        var artistas = await context.Artista.AsNoTracking()
            .Where(a => idsTop.Contains(a.IdArtista))
            .Select(a => new ArtistaCardViewModel
            {
                Id = a.IdArtista,
                Nome = a.NomeArtista,
                Foto = a.IdArtistaNavigation.CaminhoFotoPerfil!
            })
            .ToListAsync();
        model.ArtistasMaisTocados = idsTop
            .Select(i => artistas.FirstOrDefault(a => a.Id == i))
            .OfType<ArtistaCardViewModel>()
            .ToList();

        // Últimas avaliações com comentário
        model.UltimasAvaliacoes = (await context.Avaliacao.AsNoTracking()
            .Where(a => a.IdOuvinte == idUsuario && a.Comentario != null)
            .OrderByDescending(a => a.DataAvaliacao)
            .Take(2)
            .Select(a => new
            {
                a.Comentario,
                a.Nota,
                Titulo = a.IdMusicaNavigation.NomeMusica,
                Artista = a.IdMusicaNavigation.IdArtistaNavigation.NomeArtista,
                Capa = a.IdMusicaNavigation.IdAlbumNavigation != null
                    ? a.IdMusicaNavigation.IdAlbumNavigation.CapaAlbum : null
            })
            .ToListAsync())
            .Select(a => new AvaliacaoItemViewModel
            {
                Autor = usuario.NomeUsuario,
                Foto = usuario.CaminhoFotoPerfil!,
                Comentario = a.Comentario!,
                Estrelas = a.Nota,
                Musica = new MusicaItemViewModel { Titulo = a.Titulo, Artista = a.Artista, Capa = a.Capa! }
            })
            .ToList();

        return View(model);
    }
}
