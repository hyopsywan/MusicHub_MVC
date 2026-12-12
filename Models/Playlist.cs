using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class Playlist
{
    public bool Privada { get; set; }

    public int IdPlaylist { get; set; }

    public string NomePlaylist { get; set; } = null!;

    public string? CapaPlaylist { get; set; }

    public bool Favorita { get; set; }

    public DateTime DataCriacao { get; set; }

    public int IdOuvinte { get; set; }

    public virtual Ouvinte IdOuvinteNavigation { get; set; } = null!;

    public virtual ICollection<PlaylistMusica> PlaylistMusica { get; set; } = new List<PlaylistMusica>();
}
