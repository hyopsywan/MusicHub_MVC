using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class Artista
{
    public int IdArtista { get; set; }

    public string NomeArtista { get; set; } = null!;

    public int? IdUsuario { get; set; } // perguntar pro chat se eh necessario msm esse idusuario pois ja tem a fk la embaixo q acessa um idusuario

    public virtual ICollection<Album> Album { get; set; } = new List<Album>();

    public virtual ICollection<ArtistaRedeSocial> ArtistaRedeSocial { get; set; } = new List<ArtistaRedeSocial>();

    public virtual Usuario IdArtistaNavigation { get; set; } = null!;

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();

    public virtual ICollection<SegueArtista> SegueArtista { get; set; } = new List<SegueArtista>();
}
