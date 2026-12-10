namespace MusicHub_MVC.ViewModels;

public class MusicaItemViewModel
{
    public string Titulo { get; set; } = string.Empty;
    public string Artista { get; set; } = string.Empty;
    public string? Capa { get; set; }
    public int? DuracaoSegundos { get; set; }
    public string? Duracao => DuracaoSegundos is int s and > 0 ? $"{s / 60}:{s % 60:00}" : null;
    public int? Posicao { get; set; }
    public long? Reproducoes { get; set; }
}

public class AvaliacaoItemViewModel
{
    public string Autor { get; set; } = string.Empty;
    public string? Foto { get; set; }
    public int Estrelas { get; set; }
    public string Comentario { get; set; } = string.Empty;
    public MusicaItemViewModel Musica { get; set; } = new();
}

public class ArtistaCardViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Foto { get; set; }
}

public class LancamentoItemViewModel
{
    public string Titulo { get; set; } = string.Empty;
    public string? Capa { get; set; }
    public string? Legenda { get; set; }
}
