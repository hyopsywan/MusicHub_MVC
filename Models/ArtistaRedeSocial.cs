using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class ArtistaRedeSocial
{
    public int IdRedeSocial { get; set; }

    public int IdArtista { get; set; }

    public string UrlRede { get; set; } = null!;

    public virtual Artista IdArtistaNavigation { get; set; } = null!;
}
