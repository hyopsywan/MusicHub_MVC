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
        
        public string CaminhoFoto {get; set;} = null!;

        public IFormFile Foto { get; set; } = null!;    

        [Required(ErrorMessage = "Informe o nome da música.")]
        [StringLength(100)]
        public string NomeMusica { get; set; } = null!;

        [Required(ErrorMessage = "Informe o nome do artista.")]
        [StringLength(100)]
        public string NomeArtista {get; set;} = null!;

        [Required(ErrorMessage = "Informe o nome do album.")]
        public string NomeAlbum {get; set;} = null!;

        public DateTime? DataLancamento {get; set;}

        [Required(ErrorMessage = "Informe a descrição.")]
        [StringLength(200)]
        public string Descricao {get; set;} = null!;
    }
}