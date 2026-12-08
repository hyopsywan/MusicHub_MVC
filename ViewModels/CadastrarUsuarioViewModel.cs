using System.ComponentModel.DataAnnotations;

namespace MusicHub_MVC.ViewModels;

public class CadastrarUsuarioViewModel
{
    [Required(ErrorMessage = "Informe o nome completo.")]
    [StringLength(100)]
    public string Nome { get; set;} = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(100)]
    public string Email { get; set;} = string.Empty;

    [Required(ErrorMessage = "Selecione o tipo de usuário.")]
    public string TipoUsuario {get; set;} = string.Empty;

    [StringLength(20)]
    public string? Celular {get; set;}

}