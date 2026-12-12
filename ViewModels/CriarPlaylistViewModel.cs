using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace MusicHub_MVC.ViewModels;

/// <summary>
/// Dados de entrada para criação de uma nova playlist.
/// </summary>
public class CriarPlaylistViewModel
{
    [Required(ErrorMessage = "Informe o nome da playlist.")]
    [StringLength(100, ErrorMessage = "O nome da playlist deve ter no máximo 100 caracteres.")]
    public string NomePlaylist { get; set; } = string.Empty;

    public bool Privada { get; set; }

    public IFormFile? Capa { get; set; }
}
