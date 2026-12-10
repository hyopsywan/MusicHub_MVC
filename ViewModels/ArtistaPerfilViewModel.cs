namespace MusicHub_MVC.ViewModels;

public class RedeSocialViewModel
{
    public string Url { get; set; } = string.Empty;
}

public class ArtistaPerfilViewModel
{
    public int IdArtista { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Banner { get; set; }
    public string? Foto { get; set; }

    public int Seguidores { get; set; }
    public int OuvintesMensais { get; set; }
    public int TotalAvaliacoes { get; set; }

    public List<string> Sobre { get; set; } = [];
    public List<RedeSocialViewModel> Redes { get; set; } = [];
    public List<MusicaItemViewModel> MusicasPopulares { get; set; } = [];
    public List<LancamentoItemViewModel> Lancamentos { get; set; } = [];
    public List<AvaliacaoItemViewModel> Avaliacoes { get; set; } = [];
}
