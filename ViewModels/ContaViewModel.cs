using System.ComponentModel.DataAnnotations;

namespace MusicHub_MVC.ViewModels;

public class ContaViewModel
{
    [Display(Name = "Nome de usuário")]
    [Required(ErrorMessage = "Informe o nome de usuário"), StringLength(100)]
    public string? NomeUsuario { get; set; }

    [Display(Name = "Primeiro nome")]
    [Required(ErrorMessage = "Informe o primeiro nome"), StringLength(50)]
    public string? PrimeiroNome { get; set; }

    [Display(Name = "Sobrenome")]
    [StringLength(49)]   // NomeCivil = "Primeiro Sobrenome" cabe em 100
    public string? Sobrenome { get; set; }

    [Display(Name = "E-mail")]
    [Required(ErrorMessage = "Informe o e-mail"), EmailAddress(ErrorMessage = "Informe um e-mail válido"), StringLength(150)]
    public string? Email { get; set; }

    [Display(Name = "Localização")]
    [StringLength(100)]
    public string? Localizacao { get; set; }

    [Display(Name = "Pronomes")]
    [StringLength(30)]
    public string? Pronomes { get; set; }

    [Display(Name = "Bio")]
    [StringLength(500, ErrorMessage = "A bio pode ter até 500 caracteres")]
    public string? Bio { get; set; }

    public IFormFile? Foto { get; set; }
    public IFormFile? Banner { get; set; }

    // Só para reexibir as imagens atuais (não vêm do formulário)
    public string? FotoAtual { get; set; }
    public string? BannerAtual { get; set; }
}
