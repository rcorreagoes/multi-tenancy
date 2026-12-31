using Microsoft.EntityFrameworkCore;
using MultiTenancy.Application.Comum;
using MultiTenancy.Domain.Empresas;

namespace MultiTenancy.Infrastructure.Tenant;

internal class ProvisionadorTenant(string connectionString) : IProvisionadorTenant
{
    public async Task ProvisionarAsync(SchemaTenant schema, CancellationToken ct)
    {
        var options = new DbContextOptionsBuilder<TenantDbContext>();
        TenantDbContext.Configurar(options, connectionString, schema);
        await using var db = new TenantDbContext(options.Options);

        // DDL não aceita parâmetros; o nome é seguro porque SchemaTenant só nasce de um Guid.
        var sql = $"CREATE SCHEMA IF NOT EXISTS \"{schema.Nome}\"";
        await db.Database.ExecuteSqlRawAsync(sql, ct);
        await db.Database.MigrateAsync(ct);
    }
}
