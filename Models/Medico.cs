using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace API_VSCode.Models;

public class Medico
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nome { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public ICollection<Paciente> Pacientes { get; set; }
}