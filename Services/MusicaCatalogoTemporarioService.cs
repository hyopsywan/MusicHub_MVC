using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using MusicHub_MVC.Data;
using MusicHub_MVC.Models;
using MusicHub_MVC.ViewModels;

namespace MusicHub_MVC.Services;

/// <summary>
/// Implementação temporária do catálogo de músicas: consulta o banco quando houver músicas reais
/// e utiliza uma lista mockada desacoplada enquanto o módulo de Músicas não estiver pronto.
/// </summary>
public class MusicaCatalogoTemporarioService(AppDbContext context) : IMusicaCatalogoService
{
    private static readonly ConcurrentDictionary<int, ConcurrentDictionary<int, byte>> _faixasTemporariasPorPlaylist = new();

    private static readonly List<MusicaCatalogoItemViewModel> _catalogoMock =
    [
        new() { IdMusica = 1001, NomeMusica = "Californication", NomeArtista = "Red Hot Chili Peppers", CapaUrl = "/imgs/musicas/californication.png", DuracaoSegundos = 329 },
        new() { IdMusica = 1002, NomeMusica = "Scar Tissue", NomeArtista = "Red Hot Chili Peppers", CapaUrl = "/imgs/musicas/faixa1.png", DuracaoSegundos = 217 },
        new() { IdMusica = 1003, NomeMusica = "Chop Suey!", NomeArtista = "System of a Down", CapaUrl = "/imgs/musicas/faixa2.png", DuracaoSegundos = 210 },
        new() { IdMusica = 1004, NomeMusica = "London Calling", NomeArtista = "The Clash", CapaUrl = "/imgs/musicas/faixa3.png", DuracaoSegundos = 199 },
        new() { IdMusica = 1005, NomeMusica = "Wonderwall", NomeArtista = "Oasis", CapaUrl = "/imgs/musicas/faixa4.png", DuracaoSegundos = 258 },
        new() { IdMusica = 1006, NomeMusica = "Three Little Birds", NomeArtista = "Bob Marley & The Wailers", CapaUrl = "/imgs/musicas/faixa5.png", DuracaoSegundos = 180 },
        new() { IdMusica = 1007, NomeMusica = "Dias de Luta, Dias de Glória", NomeArtista = "Charlie Brown Jr.", CapaUrl = "/imgs/musicas/faixa6.png", DuracaoSegundos = 146 },
        new() { IdMusica = 1008, NomeMusica = "Blank Space", NomeArtista = "Taylor Swift", CapaUrl = "/imgs/musicas/faixa7.png", DuracaoSegundos = 231 },
        new() { IdMusica = 1009, NomeMusica = "Burguesinha", NomeArtista = "Seu Jorge", CapaUrl = "/imgs/musicas/faixa8.png", DuracaoSegundos = 294 }
    ];

    public async Task<List<MusicaCatalogoItemViewModel>> ListarDisponiveisAsync(string? termoBusca = null, int? idPlaylist = null)
    {
        var idsNaPlaylist = idPlaylist.HasValue
            ? await ListarIdsFaixasDaPlaylistAsync(idPlaylist.Value)
            : [];

        var termo = termoBusca?.Trim();
        var possuiMusicasNoBanco = await context.Musica.AnyAsync();

        if (possuiMusicasNoBanco)
        {
            var query = context.Musica
                .Include(m => m.IdArtistaNavigation)
                .Include(m => m.IdAlbumNavigation)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(termo))
            {
                query = query.Where(m =>
                    m.NomeMusica.Contains(termo) ||
                    m.IdArtistaNavigation.NomeArtista.Contains(termo));
            }

            var musicasBanco = await query
                .OrderBy(m => m.NomeMusica)
                .Take(30)
                .Select(m => new MusicaCatalogoItemViewModel
                {
                    IdMusica = m.IdMusica,
                    NomeMusica = m.NomeMusica,
                    NomeArtista = m.IdArtistaNavigation.NomeArtista,
                    CapaUrl = string.IsNullOrWhiteSpace(m.IdAlbumNavigation != null ? m.IdAlbumNavigation.CapaAlbum : null)
                        ? "/imgs/musicas/californication.png"
                        : m.IdAlbumNavigation!.CapaAlbum!,
                    DuracaoSegundos = m.DuracaoSegundos,
                    JaAdicionada = idsNaPlaylist.Contains(m.IdMusica)
                })
                .ToListAsync();

            return musicasBanco;
        }

        IEnumerable<MusicaCatalogoItemViewModel> resultadoMock = _catalogoMock;

        if (!string.IsNullOrWhiteSpace(termo))
        {
            resultadoMock = resultadoMock.Where(m =>
                m.NomeMusica.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                m.NomeArtista.Contains(termo, StringComparison.OrdinalIgnoreCase));
        }

        return resultadoMock
            .Select(m => new MusicaCatalogoItemViewModel
            {
                IdMusica = m.IdMusica,
                NomeMusica = m.NomeMusica,
                NomeArtista = m.NomeArtista,
                CapaUrl = m.CapaUrl,
                DuracaoSegundos = m.DuracaoSegundos,
                JaAdicionada = idsNaPlaylist.Contains(m.IdMusica)
            })
            .ToList();
    }

    public async Task<HashSet<int>> ListarIdsFaixasDaPlaylistAsync(int idPlaylist)
    {
        var idsBanco = await context.PlaylistMusica
            .Where(pm => pm.IdPlaylist == idPlaylist)
            .Select(pm => pm.IdMusica)
            .ToListAsync();

        var resultado = new HashSet<int>(idsBanco);

        if (_faixasTemporariasPorPlaylist.TryGetValue(idPlaylist, out var idsTemporarios))
        {
            foreach (var id in idsTemporarios.Keys)
            {
                resultado.Add(id);
            }
        }

        return resultado;
    }

    public async Task<bool> AdicionarFaixaNaPlaylistAsync(int idPlaylist, int idMusica)
    {
        var existeNoBanco = await context.Musica.AnyAsync(m => m.IdMusica == idMusica);

        if (existeNoBanco)
        {
            var jaVinculada = await context.PlaylistMusica
                .AnyAsync(pm => pm.IdPlaylist == idPlaylist && pm.IdMusica == idMusica);

            if (!jaVinculada)
            {
                context.PlaylistMusica.Add(new PlaylistMusica
                {
                    IdPlaylist = idPlaylist,
                    IdMusica = idMusica,
                    DataAdicao = DateTime.Now
                });

                await context.SaveChangesAsync();
            }

            return true;
        }

        var existeNoMock = _catalogoMock.Any(m => m.IdMusica == idMusica);
        if (!existeNoMock)
        {
            return false;
        }

        var faixasDaPlaylist = _faixasTemporariasPorPlaylist
            .GetOrAdd(idPlaylist, _ => new ConcurrentDictionary<int, byte>());

        faixasDaPlaylist.TryAdd(idMusica, 0);
        return true;
    }
}
