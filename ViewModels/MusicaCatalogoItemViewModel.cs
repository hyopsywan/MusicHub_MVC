namespace MusicHub_MVC.ViewModels;

/// <summary>
/// Representa uma faixa disponível para exibição e seleção no modal Adicionar Faixa.
/// </summary>
public class MusicaCatalogoItemViewModel
{
    public int IdMusica { get; set; }

    public string NomeMusica { get; set; } = string.Empty;

    public string NomeArtista { get; set; } = string.Empty;

    public string CapaUrl { get; set; } = "/imgs/musicas/californication.png";

    public int? DuracaoSegundos { get; set; }

    public bool JaAdicionada { get; set; }

    public string DuracaoFormatada
    {
        get
        {
            if (!DuracaoSegundos.HasValue || DuracaoSegundos.Value <= 0)
            {
                return "--:--";
            }

            var tempo = TimeSpan.FromSeconds(DuracaoSegundos.Value);
            return $"{(int)tempo.TotalMinutes}:{tempo.Seconds:D2}";
        }
    }
}
