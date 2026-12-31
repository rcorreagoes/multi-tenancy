using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MultiTenancy.Domain.Empresas;
using MultiTenancy.Infrastructure.Global;
using MultiTenancy.Infrastructure.Tenant;

namespace MultiTenancy.Infrastructure;

// Usadas apenas pelo "dotnet ef migrations add", que não abre conexão.

internal class GlobalDbContextFactory : IDesignTimeDbContextFactory<GlobalDbContext>
{
    public GlobalDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<GlobalDbContext>().UseNpgsql("Host=localhost").Options);
}

internal class TenantDbContextFactory : IDesignTimeDbContextFactory<TenantDbContext>
{
    public TenantDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<TenantDbContext>();
        TenantDbContext.Configurar(options, "Host=localhost", SchemaTenant.Para(Guid.Empty));
        return new(options.Options);
    }
}
