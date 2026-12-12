using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.Identity.Client;

namespace MusicHub_MVC.ViewModels;

public class EditarMusicaViewModel
{
    public int IdMusica { get; set; }

    [Required(ErrorMessage = "idmusica error")]
    [StringLength(100)]
    public string NomeMusica { get; set; } = string.Empty;

    [Required(ErrorMessage = "musica error")]
    [StringLength(100)]

    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "descricao error")]
    [StringLength(100)]

    public int? DuracaoSegundos { get; set; }

    public DateOnly? DataLancamento { get; set; }

    public int IdArtista { get; set; }

    public int? IdAlbum { get; set; }

    public IFormFile? Foto { get; set; }

}