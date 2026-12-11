using MusicHub_MVC.ViewModels;

namespace MusicHub_MVC.Services;



public interface IMusicaCatalogoService
{
    Task<List<MusicaCatalogoItemViewModel>> ListarDisponiveisAsync(string? termoBusca = null, int? idPlaylist = null);

    Task<HashSet<int>> ListarIdsFaixasDaPlaylistAsync(int idPlaylist);

    Task<bool> AdicionarFaixaNaPlaylistAsync(int idPlaylist, int idMusica);
}
