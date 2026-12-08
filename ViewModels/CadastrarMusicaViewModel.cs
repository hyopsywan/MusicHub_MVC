using System.ComponentModel.DataAnnotations;
using Microsoft.Identity.Client.NativeInterop;

namespace MusicHub_MVC.ViewModels;

public class CadastrarMusicaViewModel
{
    
    [Required(ErrorMessage = "Informe o título  da música.")]
    [StringLength(100)]
    public string Titulo {get; set;} = string.Empty;

    [Required(ErrorMessage = "Informe o nome do artista.")]
    [StringLength(100)]
    public string Artista {get; set;} = string.Empty;

    [Required(ErrorMessage = "Informe o nome do álbum.")]
    [StringLength(100)]
    public string Album {get; set;} = string.Empty;

    [Required(ErrorMessage = "Informe o gênero musical.")]
    [StringLength(100)]
    public string Genero {get; set;} = string.Empty;

    public IFormFile? Foto { get; set;}

}