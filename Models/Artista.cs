using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class Artista
{
    // IdArtista é a chave primária e também a FK para Usuario.IdUsuario
    public int IdArtista { get; set; }

    public string NomeArtista { get; set; } = null!;

    public virtual Usuario IdArtistaNavigation { get; set; } = null!;

    public virtual ICollection<Album> Album { get; set; } = new List<Album>();

    public virtual ICollection<ArtistaRedeSocial> ArtistaRedeSocial { get; set; } = new List<ArtistaRedeSocial>();

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();

    public virtual ICollection<SegueArtista> SegueArtista { get; set; } = new List<SegueArtista>();
}
