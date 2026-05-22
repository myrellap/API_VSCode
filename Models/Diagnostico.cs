using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_VSCode.Models;

public class Diagnostico
{
    public int Id { get; set; }

    [Required]
    public string Descricao { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    [ForeignKey("Paciente")]
    public int PacienteId { get; set; }
    public Paciente Paciente { get; set; }

    public Tratamento Tratamento { get; set; }

}