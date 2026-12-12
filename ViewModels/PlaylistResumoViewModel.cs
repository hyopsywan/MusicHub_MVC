namespace MusicHub_MVC.ViewModels;

/// <summary>
/// Dados resumidos de uma playlist exibida nos carrosseis da tela de Playlists.
/// </summary>
public class PlaylistResumoViewModel
{
    public int IdPlaylist { get; set; }

    public string NomePlaylist { get; set; } = string.Empty;

    public string CapaPlaylist { get; set; } = "/imgs/playlist/capa-padrao.svg";

    public bool Favorita { get; set; }

    public bool Privada { get; set; }

    public DateTime DataCriacao { get; set; }

    public int QuantidadeFaixas { get; set; }
}
