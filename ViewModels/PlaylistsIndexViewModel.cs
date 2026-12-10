namespace MusicHub_MVC.ViewModels;

/// <summary>
/// ViewModel principal da tela de Playlists.
/// </summary>
public class PlaylistsIndexViewModel
{
    public List<PlaylistResumoViewModel> SuasPlaylists { get; set; } = new();

    public List<PlaylistResumoViewModel> PlaylistsRecentes { get; set; } = new();

    public List<PlaylistResumoViewModel> PlaylistsMaisOuvidas { get; set; } = new();

    public CriarPlaylistViewModel CriarPlaylist { get; set; } = new();

    public List<MusicaCatalogoItemViewModel> MusicasDisponiveis { get; set; } = new();
}
