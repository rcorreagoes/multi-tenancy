using Microsoft.EntityFrameworkCore;
using MultiTenancy.Domain.Empresas;
using MultiTenancy.Domain.Produtos;
using Npgsql;

namespace MultiTenancy.Infrastructure.Tenant;

/// <summary>
/// Tabelas de uma empresa. O modelo não cita schema algum: quem decide onde
/// cada comando roda é o search_path da conexão (ver <see cref="Configurar"/>).
/// </summary>
public class TenantDbContext(DbContextOptions<TenantDbContext> options) : DbContext(options)
{
    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Produto>(e =>
        {
            e.ToTable("produto");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Nome).HasColumnName("nome").HasMaxLength(Produto.NomeTamanhoMaximo);
        });

    public static void Configurar(DbContextOptionsBuilder options, string connectionString, SchemaTenant schema)
    {
        // "public" fica de fora de propósito: se o schema não existir, o
        // comando falha em vez de cair silenciosamente em outro lugar.
        var conexao = new NpgsqlConnectionStringBuilder(connectionString) { SearchPath = schema.Nome };

        options.UseNpgsql(conexao.ConnectionString,
            npgsql => npgsql.MigrationsHistoryTable("__ef_migrations", schema.Nome));
    }
}
