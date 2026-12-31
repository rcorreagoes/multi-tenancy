using Microsoft.EntityFrameworkCore;
using MultiTenancy.Domain.Comum;
using MultiTenancy.Domain.Empresas;
using MultiTenancy.Domain.Usuarios;
using Npgsql;

namespace MultiTenancy.Infrastructure.Global;

/// <summary>Base compartilhada (schema public): empresas e usuários.</summary>
public class GlobalDbContext(DbContextOptions<GlobalDbContext> options) : DbContext(options)
{
    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Empresa>(e =>
        {
            e.ToTable("empresa");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            e.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(Empresa.NomeTamanhoMaximo);
            e.Ignore(x => x.Schema);
            e.HasIndex(x => x.Nome).IsUnique();
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("usuario");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            e.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(Usuario.NomeTamanhoMaximo);
            e.Property(x => x.Email).HasColumnName("email").HasMaxLength(Email.TamanhoMaximo)
                .HasConversion(email => email.Valor, valor => new Email(valor));
            e.Property(x => x.SenhaHash).HasColumnName("senha_hash");
            e.Property(x => x.EmpresaId).HasColumnName("empresa_id");
            e.HasIndex(x => x.Email).IsUnique();
            e.HasOne<Empresa>().WithMany().HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
        });
    }

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken ct = default)
    {
        try
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, ct);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } pg)
        {
            throw new ConflitoException(pg.TableName == "usuario"
                ? "Já existe um usuário com este email."
                : "Já existe uma empresa com este nome.");
        }
    }
}
