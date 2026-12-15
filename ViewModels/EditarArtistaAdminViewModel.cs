using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace MusicHub_MVC.ViewModels;

public class EditarArtistaAdminViewModel
{
    public int IdArtista { get; set; }

    [Required(ErrorMessage = "Informe o nome do artista.")]
    [StringLength(100, ErrorMessage = "O nome do artista deve ter no máximo 100 caracteres.")]
    [Display(Name = "Nome do artista")]
    public string NomeArtista { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "A biografia deve ter no máximo 500 caracteres.")]
    [Display(Name = "Sobre o artista")]
    public string? Bio { get; set; }

    public string? CaminhoFotoAtual { get; set; }
    public string? CaminhoBannerAtual { get; set; }

    [Display(Name = "Foto de perfil")]
    public IFormFile? Foto { get; set; }

    [Display(Name = "Banner")]
    public IFormFile? Banner { get; set; }

    [StringLength(255, ErrorMessage = "A URL deve ter no máximo 255 caracteres.")]
    [Url(ErrorMessage = "Informe uma URL válida para o Instagram.")]
    public string? Instagram { get; set; }

    [StringLength(255, ErrorMessage = "A URL deve ter no máximo 255 caracteres.")]
    [Url(ErrorMessage = "Informe uma URL válida para o Spotify.")]
    public string? Spotify { get; set; }

    [StringLength(255, ErrorMessage = "A URL deve ter no máximo 255 caracteres.")]
    [Url(ErrorMessage = "Informe uma URL válida para o YouTube.")]
    public string? YouTube { get; set; }

    [StringLength(255, ErrorMessage = "A URL deve ter no máximo 255 caracteres.")]
    [Url(ErrorMessage = "Informe uma URL válida para o X (Twitter).")]
    public string? X { get; set; }

    [StringLength(255, ErrorMessage = "A URL deve ter no máximo 255 caracteres.")]
    [Url(ErrorMessage = "Informe uma URL válida para o Facebook.")]
    public string? Facebook { get; set; }

    public List<AlbumResumoArtistaViewModel> Albuns { get; set; } = new();
    public List<MusicaResumoArtistaViewModel> Musicas { get; set; } = new();
}

public class AlbumResumoArtistaViewModel
{
    public int IdAlbum { get; set; }
    public string NomeAlbum { get; set; } = string.Empty;
    public string? CapaAlbum { get; set; }
    public DateOnly? DataLancamento { get; set; }
    public int QuantidadeFaixas { get; set; }
}

public class MusicaResumoArtistaViewModel
{
    public int IdMusica { get; set; }
    public string NomeMusica { get; set; } = string.Empty;
    public string? NomeAlbum { get; set; }
    public int? DuracaoSegundos { get; set; }
}