using System;
using System.ComponentModel.DataAnnotations;

public class Denuncia
{
    public int Id { get; set; }

    public int ComentarioId { get; set; }

    public string UsuarioId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione um motivo.")]
    public string Motivo { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public DateTime DataDenuncia { get; set; } = DateTime.Now;

    public string Status { get; set; } = "Pendente";
}