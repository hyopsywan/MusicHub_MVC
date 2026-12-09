using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MusicHub_MVC.ViewModels
{
    public class CadastrarMusicaViewModel
    {
        public int IdMusica { get; set; }
        
        public string? CaminhoFoto {get; set;}

        public IFormFile? Foto { get; set; }

        [Required(ErrorMessage = "Informe o nome da música.")]
        [StringLength(100)]
        public string NomeMusica { get; set; } = null!;

        [Required(ErrorMessage = "Informe o nome do artista.")]
        [StringLength(100)]
        public string NomeArtista {get; set;} = null!;

        [Required(ErrorMessage = "Informe o nome do album.")]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 255 caracteres.")]
        public string NomeAlbum {get; set;} = null!;

        public DateTime? DataLancamento {get; set;}

        [Required(ErrorMessage = "Informe a descrição.")]
        [StringLength(255, MinimumLength = 20, ErrorMessage = "A descrição deve ter entre 20 e 255 caracteres.")]
        public string Descricao {get; set;} = null!;
    }
}