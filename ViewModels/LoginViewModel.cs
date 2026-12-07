using System.ComponentModel.DataAnnotations;
namespace MusicHub_MVC.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Informe o e-mail")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha")]
    [StringLength(128)]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;
}
