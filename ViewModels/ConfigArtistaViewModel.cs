using System.ComponentModel.DataAnnotations;

namespace MusicHub_MVC.ViewModels;

public class ConfigArtistaViewModel
{
    [Display(Name = "Nome do artista")]
    [Required(ErrorMessage = "Informe o nome do artista"), StringLength(100)]
    public string? NomeArtista { get; set; }

    [Display(Name = "Localização")]
    [StringLength(100)]
    public string? Localizacao { get; set; }

    [Display(Name = "Bio")]
    [StringLength(500, ErrorMessage = "A bio pode ter até 500 caracteres")]
    public string? Bio { get; set; }

    [Display(Name = "E-mail comercial")]
    [Required(ErrorMessage = "Informe o e-mail"), EmailAddress(ErrorMessage = "Informe um e-mail válido"), StringLength(150)]
    public string? EmailComercial { get; set; }

    [Display(Name = "Redes sociais")]
    [RegularExpression(@"^https?://\S+\.\S+$", ErrorMessage = "Informe um link completo, ex.: https://instagram.com/suabanda")]
    [StringLength(255)]
    public string? Rede1 { get; set; }
    [Display(Name = "Rede social 2")]
    [RegularExpression(@"^https?://\S+\.\S+$", ErrorMessage = "Informe um link completo, ex.: https://instagram.com/suabanda")]
    [StringLength(255)]
    public string? Rede2 { get; set; }
    [Display(Name = "Rede social 3")]
    [RegularExpression(@"^https?://\S+\.\S+$", ErrorMessage = "Informe um link completo, ex.: https://instagram.com/suabanda")]
    [StringLength(255)]
    public string? Rede3 { get; set; }
    [Display(Name = "Rede social 4")]
    [RegularExpression(@"^https?://\S+\.\S+$", ErrorMessage = "Informe um link completo, ex.: https://instagram.com/suabanda")]
    [StringLength(255)]
    public string? Rede4 { get; set; }
    [Display(Name = "Rede social 5")]
    [RegularExpression(@"^https?://\S+\.\S+$", ErrorMessage = "Informe um link completo, ex.: https://instagram.com/suabanda")]
    [StringLength(255)]
    public string? Rede5 { get; set; }

    public IFormFile? Banner { get; set; }
    public string? BannerAtual { get; set; }
}
