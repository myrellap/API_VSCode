using System;
using System.ComponentModel.DataAnnotations;

namespace API_VSCode.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nome { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [DataType(DataType.Password)]
    public string Senha { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}