using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_VSCode.Models;

public class Agendamento
{
    public int Id { get; set; }

    [Required]
    public DateTime DataHora { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    [ForeignKey("Paciente")]
    public int PacienteId { get; set; }
    public Paciente Paciente { get; set; }

    [ForeignKey("Medico")]
    public int MedicoId { get; set; }
    public Medico Medico { get; set; }
}