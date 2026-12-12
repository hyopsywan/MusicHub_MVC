using System;
using System.Collections.Generic;

namespace MusicHub_MVC.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string NomeUsuario { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Senha { get; set; } = null!;

    public string? Telefone { get; set; }

    public string? NomeCivil { get; set; }

    public string? CaminhoFotoPerfil { get; set; }

    public string? CaminhoFotoBanner { get; set; }

    public string? Localizacao { get; set; }

    public string? Pronomes { get; set; }
    
    public string? Bio { get; set; }

    public DateTime DataCadastro { get; set; }

    public bool Excluido { get; set; }

    public virtual Administrador? Administrador { get; set; }

    public virtual Artista? Artista { get; set; }

    public virtual Estatistica? Estatistica { get; set; }

    public virtual Ouvinte? Ouvinte { get; set; }
}
