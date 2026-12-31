using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MultiTenancy.Application.Comum;
using MultiTenancy.Domain.Empresas;
using MultiTenancy.Domain.Produtos;
using MultiTenancy.Domain.Usuarios;
using MultiTenancy.Infrastructure.Global;
using MultiTenancy.Infrastructure.Seguranca;
using MultiTenancy.Infrastructure.Tenant;

namespace MultiTenancy.Infrastructure;

public static class DependencyInjection
{
    /// <remarks>Quem chama precisa registrar <see cref="ITenantAtual"/>.</remarks>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("Configure ConnectionStrings:Postgres.");
        var jwt = config.GetSection("Jwt").Get<JwtOptions>()
            ?? throw new InvalidOperationException("Configure a seção Jwt.");

        services.AddDbContext<GlobalDbContext>(o => o.UseNpgsql(connectionString));
        services.AddDbContext<TenantDbContext>((sp, o) =>
            TenantDbContext.Configurar(o, connectionString, sp.GetRequiredService<ITenantAtual>().Schema));

        services.AddScoped<IEmpresaRepository, EmpresaRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IProdutoRepository, ProdutoRepository>();
        services.AddScoped<ITransacaoGlobal, TransacaoGlobal>();
        services.AddSingleton<IProvisionadorTenant>(new ProvisionadorTenant(connectionString));

        services.AddSingleton<IHashSenha, HashSenha>();
        services.AddSingleton<IGeradorToken>(new GeradorToken(jwt));
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
        {
            o.MapInboundClaims = false;
            o.TokenValidationParameters = new()
            {
                ValidIssuer = jwt.Emissor,
                ValidAudience = jwt.Emissor,
                IssuerSigningKey = jwt.ChaveSimetrica
            };
        });

        return services;
    }

    /// <summary>Aplica as migrations na base global e no schema de cada empresa.</summary>
    public static async Task MigrarBancosAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var escopo = services.CreateAsyncScope();
        var sp = escopo.ServiceProvider;

        await sp.GetRequiredService<GlobalDbContext>().Database.MigrateAsync(ct);

        var provisionador = sp.GetRequiredService<IProvisionadorTenant>();
        foreach (var empresa in await sp.GetRequiredService<IEmpresaRepository>().ListarAsync(ct))
            await provisionador.ProvisionarAsync(empresa.Schema, ct);
    }
}
