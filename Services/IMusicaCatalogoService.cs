using MusicHub_MVC.ViewModels;

namespace MusicHub_MVC.Services;

/// <summary>
/// Contrato desacoplado para listagem, busca e associação de músicas em playlists.
/// Permite substituir a fonte mockada pelo módulo real de Músicas sem alterar Controller ou Views.
/// </summary>
public interface IMusicaCatalogoService
{
    Task<List<MusicaCatalogoItemViewModel>> ListarDisponiveisAsync(string? termoBusca = null, int? idPlaylist = null);

    Task<HashSet<int>> ListarIdsFaixasDaPlaylistAsync(int idPlaylist);

    Task<bool> AdicionarFaixaNaPlaylistAsync(int idPlaylist, int idMusica);
}
