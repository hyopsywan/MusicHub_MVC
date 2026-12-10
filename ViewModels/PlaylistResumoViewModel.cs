namespace MusicHub_MVC.ViewModels;

/// <summary>
/// Dados resumidos de uma playlist exibida nos carrosséis da tela de Playlists.
/// </summary>
public class PlaylistResumoViewModel
{
    public int IdPlaylist { get; set; }

    public string NomePlaylist { get; set; } = string.Empty;

    public string CapaPlaylist { get; set; } = "/imgs/playlist/playlist1.png";

    public bool Favorita { get; set; }

    public DateTime DataCriacao { get; set; }

    public int QuantidadeFaixas { get; set; }
}
