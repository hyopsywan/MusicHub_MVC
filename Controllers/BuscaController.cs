using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub_MVC.Data;
using MusicHub_MVC.Models;

namespace MusicHub_MVC.Controllers
{
    public class BuscaController : Controller
    {
        private readonly AppDbContext _context;

        public BuscaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("/Busca")]
        [HttpGet("/Busca/Index")]
        public IActionResult Index(string? q)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Index", "Cadastro");
            }

            return RedirectToAction("Index", "Home", new { busca = q });
        }

        [HttpGet("/Busca/Error")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("~/Views/Shared/Error.cshtml");
        }

        // Busca em Músicas, Playlists e Artistas pelo nome quando nenhum filtro específico está selecionado
        [HttpGet("/Busca/Pesquisar")]
        public async Task<IActionResult> Pesquisar(string? q, string? tipos)
        {
            var termo = (q ?? string.Empty).Trim();
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int idOuvinteLogado);

            var listaTipos = (tipos ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(t => t.ToLowerInvariant())
                .Where(t => t != "todos")
                .ToHashSet();

            bool buscarTudo = listaTipos.Count == 0;
            bool incluirMusicas = buscarTudo || listaTipos.Contains("musicas");
            bool incluirPlaylists = buscarTudo || listaTipos.Contains("playlists");
            bool incluirArtistas = buscarTudo || listaTipos.Contains("artistas");

            int limite = listaTipos.Count == 1 ? 20 : 8;

            // 1. MÚSICAS (busca pelo NomeMusica)
            var musicas = new List<object>();
            if (incluirMusicas)
            {
                try
                {
                    var queryMusicas = _context.Musica
                        .AsNoTracking()
                        .AsQueryable();

                    if (!string.IsNullOrEmpty(termo))
                    {
                        queryMusicas = queryMusicas
                            .Where(m => m.NomeMusica.Contains(termo))
                            .OrderByDescending(m => m.NomeMusica.StartsWith(termo))
                            .ThenBy(m => m.NomeMusica);
                    }
                    else
                    {
                        queryMusicas = queryMusicas.OrderByDescending(m => m.IdMusica);
                    }

                    var musicasRaw = await queryMusicas
                        .Take(limite)
                        .Select(m => new
                        {
                            m.IdMusica,
                            m.NomeMusica,
                            NomeArtista = m.IdArtistaNavigation != null ? m.IdArtistaNavigation.NomeArtista : "Artista",
                            NomeAlbum = m.IdAlbumNavigation != null ? m.IdAlbumNavigation.NomeAlbum : null,
                            Capa = m.IdAlbumNavigation != null ? m.IdAlbumNavigation.CapaAlbum : null,
                            m.DuracaoSegundos
                        })
                        .ToListAsync();

                    musicas.AddRange(musicasRaw.Select(m => new
                    {
                        id = m.IdMusica,
                        tipo = "Música",
                        titulo = m.NomeMusica,
                        subtitulo = m.NomeArtista,
                        album = m.NomeAlbum,
                        capa = string.IsNullOrWhiteSpace(m.Capa) ? "/imgs/musicas/californication.png" : m.Capa,
                        duracao = FormatarDuracao(m.DuracaoSegundos),
                        url = Url.Action("Exibir", "Musicas", new { id = m.IdMusica })
                    }));
                }
                catch
                {
                    // Mantém as demais categorias funcionando caso ocorra falha isolada
                }
            }

            // 2. PLAYLISTS (oculta playlists privadas de outros usuários)
            var playlists = new List<object>();
            if (incluirPlaylists)
            {
                try
                {
                    var queryPlaylists = _context.Playlist
                        .AsNoTracking()
                        .Where(p => !p.Privada || p.IdOuvinte == idOuvinteLogado)
                        .AsQueryable();

                    if (!string.IsNullOrEmpty(termo))
                    {
                        queryPlaylists = queryPlaylists
                            .Where(p => p.NomePlaylist.Contains(termo))
                            .OrderByDescending(p => p.NomePlaylist.StartsWith(termo))
                            .ThenBy(p => p.NomePlaylist);
                    }
                    else
                    {
                        queryPlaylists = queryPlaylists.OrderByDescending(p => p.DataCriacao);
                    }

                    var playlistsRaw = await queryPlaylists
                        .Take(limite)
                        .Select(p => new
                        {
                            p.IdPlaylist,
                            p.NomePlaylist,
                            p.CapaPlaylist,
                            p.Privada,
                            Criador = p.IdOuvinteNavigation != null && p.IdOuvinteNavigation.IdOuvinteNavigation != null
                                ? p.IdOuvinteNavigation.IdOuvinteNavigation.NomeUsuario
                                : "MusicHub",
                            TotalMusicas = p.PlaylistMusica.Count()
                        })
                        .ToListAsync();

                    playlists.AddRange(playlistsRaw.Select(p => new
                    {
                        id = p.IdPlaylist,
                        tipo = "Playlist",
                        titulo = p.NomePlaylist,
                        subtitulo = $"{p.Criador ?? "MusicHub"} • {p.TotalMusicas} {(p.TotalMusicas == 1 ? "faixa" : "faixas")}",
                        capa = string.IsNullOrWhiteSpace(p.CapaPlaylist) ? "/imgs/playlist/playlist1.png" : p.CapaPlaylist,
                        privada = p.Privada,
                        infoDireita = $"{p.TotalMusicas} {(p.TotalMusicas == 1 ? "faixa" : "faixas")}",
                        url = Url.Action("Index", "Playlists", new { id = p.IdPlaylist })
                    }));
                }
                catch
                {
                    // Mantém as demais categorias funcionando caso ocorra falha isolada
                }
            }

            // 3. ARTISTAS (busca pelo NomeArtista usando apenas colunas escalares seguras)
            var artistas = new List<object>();
            if (incluirArtistas)
            {
                try
                {
                    var queryArtistas = _context.Artista
                        .AsNoTracking()
                        .AsQueryable();

                    if (!string.IsNullOrEmpty(termo))
                    {
                        queryArtistas = queryArtistas
                            .Where(a => a.NomeArtista.Contains(termo))
                            .OrderByDescending(a => a.NomeArtista.StartsWith(termo))
                            .ThenBy(a => a.NomeArtista);
                    }
                    else
                    {
                        queryArtistas = queryArtistas.OrderBy(a => a.NomeArtista);
                    }

                    var artistasRaw = await queryArtistas
                        .Take(limite)
                        .Select(a => new
                        {
                            a.IdArtista,
                            a.NomeArtista
                        })
                        .ToListAsync();

                    if (artistasRaw.Count > 0)
                    {
                        var idsArtistas = artistasRaw.Select(a => a.IdArtista).ToList();

                        var albunsComCapa = await _context.Album
                            .AsNoTracking()
                            .Where(al => idsArtistas.Contains(al.IdArtista) && al.CapaAlbum != null && al.CapaAlbum != "")
                            .Select(al => new { al.IdArtista, al.CapaAlbum })
                            .ToListAsync();

                        var capasPorArtista = new Dictionary<int, string>();
                        foreach (var item in albunsComCapa)
                        {
                            if (!capasPorArtista.ContainsKey(item.IdArtista) && !string.IsNullOrWhiteSpace(item.CapaAlbum))
                            {
                                capasPorArtista[item.IdArtista] = item.CapaAlbum;
                            }
                        }

                        var contagemMusicas = await _context.Musica
                            .AsNoTracking()
                            .Where(m => idsArtistas.Contains(m.IdArtista))
                            .GroupBy(m => m.IdArtista)
                            .Select(g => new { IdArtista = g.Key, Total = g.Count() })
                            .ToDictionaryAsync(x => x.IdArtista, x => x.Total);

                        artistas.AddRange(artistasRaw.Select(a =>
                        {
                            int totalMusicas = contagemMusicas.TryGetValue(a.IdArtista, out var qtd) ? qtd : 0;
                            string capaFinal = capasPorArtista.TryGetValue(a.IdArtista, out var capaAlbum)
                                ? capaAlbum
                                : "/imgs/conta/artistas1.png";

                            return new
                            {
                                id = a.IdArtista,
                                tipo = "Artista",
                                titulo = a.NomeArtista,
                                subtitulo = $"{totalMusicas} {(totalMusicas == 1 ? "música" : "músicas")}",
                                capa = capaFinal,
                                infoDireita = "Artista"
                            };
                        }));
                    }
                }
                catch
                {
                    // Se não houver artistas ou falhar, retorna lista vazia sem derrubar Músicas/Playlists
                }
            }

            // 4. Playlists do usuário logado (para o botão "+")
            var minhasPlaylists = new List<object>();
            if (User.Identity?.IsAuthenticated == true && idOuvinteLogado > 0)
            {
                var lista = await _context.Playlist
                    .AsNoTracking()
                    .Where(p => p.IdOuvinte == idOuvinteLogado)
                    .OrderBy(p => p.NomePlaylist)
                    .Select(p => new { id = p.IdPlaylist, nome = p.NomePlaylist })
                    .ToListAsync();

                minhasPlaylists.AddRange(lista);
            }

            return Json(new
            {
                termo,
                buscarTudo,
                autenticado = User.Identity?.IsAuthenticated == true,
                musicas,
                playlists,
                artistas,
                minhasPlaylists
            });
        }

        // Lista as músicas de um artista específico ao clicar nele dentro do popup
        [HttpGet("/Busca/Artista/{id:int}")]
        public async Task<IActionResult> Artista(int id)
        {
            var artista = await _context.Artista
                .AsNoTracking()
                .Where(a => a.IdArtista == id)
                .Select(a => new
                {
                    a.IdArtista,
                    a.NomeArtista
                })
                .FirstOrDefaultAsync();

            if (artista == null)
                return NotFound();

            var capaAlbum = await _context.Album
                .AsNoTracking()
                .Where(al => al.IdArtista == id && al.CapaAlbum != null && al.CapaAlbum != "")
                .Select(al => al.CapaAlbum)
                .FirstOrDefaultAsync();

            var musicasRaw = await _context.Musica
                .AsNoTracking()
                .Where(m => m.IdArtista == id)
                .OrderByDescending(m => m.IdMusica)
                .Select(m => new
                {
                    m.IdMusica,
                    m.NomeMusica,
                    Capa = m.IdAlbumNavigation != null ? m.IdAlbumNavigation.CapaAlbum : null,
                    m.DuracaoSegundos
                })
                .ToListAsync();

            var musicas = musicasRaw.Select(m => new
            {
                id = m.IdMusica,
                tipo = "Música",
                titulo = m.NomeMusica,
                subtitulo = artista.NomeArtista,
                capa = string.IsNullOrWhiteSpace(m.Capa) ? "/imgs/musicas/californication.png" : m.Capa,
                duracao = FormatarDuracao(m.DuracaoSegundos),
                url = Url.Action("Exibir", "Musicas", new { id = m.IdMusica })
            });

            return Json(new
            {
                id = artista.IdArtista,
                nome = artista.NomeArtista,
                capa = !string.IsNullOrWhiteSpace(capaAlbum) ? capaAlbum : "/imgs/conta/artistas1.png",
                musicas
            });
        }

        [HttpPost("/Busca/AdicionarMusicaPlaylist")]
        public async Task<IActionResult> AdicionarMusicaPlaylist([FromBody] AdicionarPlaylistDto dto)
        {
            if (User.Identity?.IsAuthenticated != true ||
                !int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int idOuvinte))
            {
                return Unauthorized(new { sucesso = false, mensagem = "Faça login para adicionar músicas a uma playlist." });
            }

            var playlist = await _context.Playlist
                .FirstOrDefaultAsync(p => p.IdPlaylist == dto.IdPlaylist && p.IdOuvinte == idOuvinte);

            if (playlist == null)
            {
                return NotFound(new { sucesso = false, mensagem = "Playlist não encontrada." });
            }

            bool jaExiste = await _context.PlaylistMusica
                .AnyAsync(pm => pm.IdPlaylist == dto.IdPlaylist && pm.IdMusica == dto.IdMusica);

            if (jaExiste)
            {
                return Ok(new { sucesso = true, mensagem = $"Essa música já está em \"{playlist.NomePlaylist}\"." });
            }

            _context.PlaylistMusica.Add(new PlaylistMusica
            {
                IdPlaylist = dto.IdPlaylist,
                IdMusica = dto.IdMusica,
                DataAdicao = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return Ok(new { sucesso = true, mensagem = $"Adicionada à playlist \"{playlist.NomePlaylist}\"!" });
        }

        private static string FormatarDuracao(int? segundos)
        {
            if (!segundos.HasValue || segundos.Value <= 0)
                return "--:--";

            var ts = TimeSpan.FromSeconds(segundos.Value);
            return ts.TotalHours >= 1
                ? ts.ToString(@"h\:mm\:ss")
                : ts.ToString(@"m\:ss");
        }

        public class AdicionarPlaylistDto
        {
            public int IdPlaylist { get; set; }
            public int IdMusica { get; set; }
        }
    }
}
