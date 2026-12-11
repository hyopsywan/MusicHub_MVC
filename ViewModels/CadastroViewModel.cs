using System.ComponentModel.DataAnnotations;
namespace MusicHub_MVC.ViewModels;

public class CadastroViewModel
{
    [Required(ErrorMessage = "Informe o usuário")]
    [StringLength(100)]
    public string NomeUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Use de 8 a 128 caracteres")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme a senha")]
    [Compare(nameof(Senha), ErrorMessage = "As senhas não são iguais")]
    [DataType(DataType.Password)]
    public string ConfirmarSenha { get; set; } = string.Empty;
}
