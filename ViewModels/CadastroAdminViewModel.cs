using System.ComponentModel.DataAnnotations;

namespace MusicHub_MVC.ViewModels;

public class CadastroAdminViewModel
{
    [Required(ErrorMessage = "Informe o nome de usuário."), StringLength(100)]
    public string NomeUsuario { get; set; } = string.Empty;

    [StringLength(100)]
    public string? NomeCivil { get; set; }

    [Required(ErrorMessage = "Informe o e-mail."), EmailAddress(ErrorMessage = "E-mail inválido."), StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha."), MinLength(6, ErrorMessage = "Mínimo de 6 caracteres."), DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;

    [Compare(nameof(Senha), ErrorMessage = "As senhas não conferem."), DataType(DataType.Password)]
    public string ConfirmarSenha { get; set; } = string.Empty;
}
