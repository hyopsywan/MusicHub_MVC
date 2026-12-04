using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MusicHub_MVC.ViewModels
{
    public class CadastrarMusicaViewModel
    {
        [Required(ErrorMessage = "Informe o nome completo.")]
        [StringLength(100)]
        public string NomeMusica { get; set; } = null!;

        [Required(ErrorMessage = "Informe o nome do artista.")]
        [StringLength(100)]
        public string NomeArtista {get; set;} = null!;

        public string? NomeAlbum {get; set;}

        public DateTime? DataLancamento {get; set;}

        [Required(ErrorMessage = "Informe a descrição.")]
        [StringLength(200)]
        public string Descricao {get; set;} = null!;
    }
}