using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_VSCode.Models;

public class Tratamento
{
    public int Id { get; set; }

    [Required]
    public string Descricao { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    [ForeignKey("Diagnostico")]
    public int DiagnosticoId { get; set; }
    public Diagnostico Diagnostico { get; set; }
}