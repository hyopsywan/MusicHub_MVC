using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using MusicHub_MVC.Models;

namespace MusicHub_MVC.ViewModels;

public class ExibirMusicaViewModel
{
    public Musica? Musica { get; set; }

    public List<Avaliacao> Avaliacao { get; set; } = new List<Avaliacao>();

    public Estatistica? Estatistica { get; set; }

    public bool UsuarioCurtiu { get; set; }

    public int TotalCurtidas { get; set; }

    public int IdMusica { get; set; }
    [Range(1, 5, ErrorMessage = "Selecione de 1 a 5 estrelas para avaliar.")]
    public int Nota { get; set; }

    [Required(ErrorMessage = "O comentário é obrigatório.")]
    [StringLength(255, MinimumLength = 10, ErrorMessage = "A descrição deve ter entre 10 e 255 caracteres.")]
    public string Comentario { get; set; } = null!;

    [ValidateNever]
    public Denuncia Denuncia { get; set; } = new();

    public string? CaminhoFoto { get; set; }

    public IFormFile? Foto { get; set; }
}