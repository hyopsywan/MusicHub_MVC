namespace MusicHub_MVC.ViewModels;

/// Dados resumidos de uma playlist exibida nos carrosseis da tela de Playlists.
/// 
public class PlaylistResumoViewModel
{
    public int IdPlaylist { get; set; }

    public string NomePlaylist { get; set; } = string.Empty;

    public string CapaPlaylist { get; set; } = "/imgs/playlist/capa-padrao.svg";

    public bool Favorita { get; set; }

    public DateTime DataCriacao { get; set; }

    public int QuantidadeFaixas { get; set; }
}
