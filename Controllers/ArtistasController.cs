using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub_MVC.Data;
using MusicHub_MVC.ViewModels;

namespace MusicHub_MVC.Controllers;

[AllowAnonymous]
public class ArtistasController(AppDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Detalhes(int id)
    {
        var artista = await context.Artista.AsNoTracking()
            .Where(a => a.IdArtista == id && !a.IdArtistaNavigation.Excluido)
            .Select(a => new
            {
                a.NomeArtista,
                Banner = a.IdArtistaNavigation.CaminhoFotoBanner,
                Foto = a.IdArtistaNavigation.CaminhoFotoPerfil,
                Bio = a.IdArtistaNavigation.Bio
            })
            .SingleOrDefaultAsync();
        if (artista is null) return NotFound();

        var desde = DateTime.Now.AddDays(-30);

        var model = new ArtistaPerfilViewModel
        {
            IdArtista = id,
            Nome = artista.NomeArtista,
            Banner = artista.Banner!,
            Foto = artista.Foto!,
            Sobre = (artista.Bio ?? string.Empty)
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList()
        };

        model.Seguidores = await context.SegueArtista.CountAsync(s => s.IdArtista == id);
        model.TotalAvaliacoes = await context.Avaliacao.CountAsync(a => a.IdMusicaNavigation.IdArtista == id);
        model.OuvintesMensais = await context.Reproducao
            .Where(r => r.IdMusicaNavigation.IdArtista == id && r.DataReproducao >= desde)
            .Select(r => r.IdOuvinte)
            .Distinct()
            .CountAsync();

        // Músicas populares (mais reproduzidas)
        var populares = await context.Musica.AsNoTracking()
            .Where(m => m.IdArtista == id)
            .Select(m => new
            {
                m.NomeMusica,
                m.DuracaoSegundos,
                Capa = m.IdAlbumNavigation != null ? m.IdAlbumNavigation.CapaAlbum : null,
                Plays = m.Reproducao.Count
            })
            .OrderByDescending(x => x.Plays)
            .Take(10)
            .ToListAsync();
        model.MusicasPopulares = populares
            .Select((x, i) => new MusicaItemViewModel
            {
                Posicao = i + 1,
                Titulo = x.NomeMusica,
                Artista = artista.NomeArtista,
                Capa = x.Capa!,
                Reproducoes = x.Plays,
                DuracaoSegundos = x.DuracaoSegundos
            })
            .ToList();

        // Lançamentos (álbuns mais recentes)
        // Não há coluna "tipo": álbum com 1 faixa é exibido como Single.
        model.Lancamentos = (await context.Album.AsNoTracking()
                .Where(al => al.IdArtista == id)
                .OrderByDescending(al => al.DataLancamento)
                .ThenByDescending(al => al.IdAlbum)
                .Take(6)
                .Select(al => new { al.NomeAlbum, al.CapaAlbum, al.DataLancamento, Faixas = al.Musica.Count })
                .ToListAsync())
            .Select(al => new LancamentoItemViewModel
            {
                Titulo = al.NomeAlbum,
                Capa = al.CapaAlbum!,
                Legenda = al.DataLancamento is DateOnly d
                    ? $"{d.Year} . {(al.Faixas == 1 ? "Single" : "Álbum")}"
                    : null
            })
            .ToList();

        // Redes sociais (só http/https)
        // Só links http/https (evita javascript: etc. vindo de dados antigos)
        model.Redes = await context.ArtistaRedeSocial.AsNoTracking()
            .Where(r => r.IdArtista == id &&
                        (r.UrlRede.StartsWith("http://") || r.UrlRede.StartsWith("https://")))
            .Select(r => new RedeSocialViewModel { Url = r.UrlRede })
            .ToListAsync();

        // Últimas avaliações com comentário
        model.Avaliacoes = (await context.Avaliacao.AsNoTracking()
                .Where(a => a.IdMusicaNavigation.IdArtista == id && a.Comentario != null)
                .OrderByDescending(a => a.DataAvaliacao)
                .Take(2)
                .Select(a => new
                {
                    a.Comentario,
                    a.Nota,
                    Autor = a.IdOuvinteNavigation.IdOuvinteNavigation.NomeUsuario,
                    Foto = a.IdOuvinteNavigation.IdOuvinteNavigation.CaminhoFotoPerfil,
                    Titulo = a.IdMusicaNavigation.NomeMusica,
                    Capa = a.IdMusicaNavigation.IdAlbumNavigation != null
                        ? a.IdMusicaNavigation.IdAlbumNavigation.CapaAlbum : null
                })
                .ToListAsync())
            .Select(a => new AvaliacaoItemViewModel
            {
                Autor = a.Autor,
                Foto = a.Foto!,
                Comentario = a.Comentario!,
                Estrelas = a.Nota,
                Musica = new MusicaItemViewModel { Titulo = a.Titulo, Artista = artista.NomeArtista, Capa = a.Capa! }
            })
            .ToList();

        return View(model);
    }
}
