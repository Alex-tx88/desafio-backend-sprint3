using Microsoft.EntityFrameworkCore;
using SistemaProdutos.API.Models;

namespace SistemaProdutos.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>().HasIndex(u => u.Email).IsUnique();

        modelBuilder.Entity<Produto>()
            .Property(p => p.Estoque)
            .HasDefaultValue(0);

        modelBuilder.Entity<Produto>()
            .Property(p => p.DataCadastro)
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
        
        modelBuilder.Entity<Usuario>()
            .Property(u => u.Role)
            .HasDefaultValue("User");
    }
}