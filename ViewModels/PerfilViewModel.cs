namespace MusicHub_MVC.ViewModels;

public class PerfilViewModel
{
    public int IdUsuario { get; set; }
    public string NomeUsuario { get; set; } = string.Empty;
    public string? NomeCivil { get; set; }
    public string? Localizacao { get; set; }
    public string? Pronomes { get; set; }
    public string? Bio { get; set; }
    public string? Foto { get; set; }
    public string? Banner { get; set; }

    public int Execucoes { get; set; }
    public int Playlists { get; set; }
    public int Favoritos { get; set; }
    public int Comentarios { get; set; }

    public List<MusicaItemViewModel> FaixasRecentes { get; set; } = [];
    public List<PlaylistCardViewModel> PlaylistsFavoritas { get; set; } = [];
    public List<ArtistaCardViewModel> ArtistasMaisTocados { get; set; } = [];
    public List<AvaliacaoItemViewModel> UltimasAvaliacoes { get; set; } = [];
}

public class PlaylistCardViewModel
{
    public string Nome { get; set; } = string.Empty;
    public string? Capa { get; set; }
    public string Artistas { get; set; } = string.Empty;
}
