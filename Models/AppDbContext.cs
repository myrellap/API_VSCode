using Microsoft.EntityFrameworkCore;

namespace API_VSCode.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options) { }

    public DbSet<Agendamento> Agendamentos => Set<Agendamento>();
    public DbSet<Diagnostico> Diagnosticos => Set<Diagnostico>();
    public DbSet<Exame> Exames => Set<Exame>();
    public DbSet<HistoricoClinico> HistoricosClinicos => Set<HistoricoClinico>();
    public DbSet<Medico> Medicos => Set<Medico>();
    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Relatorio> Relatorios => Set<Relatorio>();
    public DbSet<Tratamento> Tratamentos => Set<Tratamento>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
}