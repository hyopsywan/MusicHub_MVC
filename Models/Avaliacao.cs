using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class Avaliacao
{
    public int IdAvaliacao { get; set; }

    public int IdOuvinte { get; set; }

    public int IdMusica { get; set; }

    public int Nota { get; set; }

    public string Comentario { get; set; } = null!;

    public DateTime DataAvaliacao { get; set; }

    public virtual Musica IdMusicaNavigation { get; set; } = null!;

    public virtual Ouvinte IdOuvinteNavigation { get; set; } = null!;
}
