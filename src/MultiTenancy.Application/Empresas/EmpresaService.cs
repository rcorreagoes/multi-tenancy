using MultiTenancy.Application.Comum;
using MultiTenancy.Domain.Empresas;

namespace MultiTenancy.Application.Empresas;

public record CriarEmpresa(string? Nome);

public record EmpresaDto(Guid Id, string Nome, string Schema);

public class EmpresaService(
    IEmpresaRepository empresas,
    IProvisionadorTenant provisionador,
    ITransacaoGlobal transacao)
{
    public async Task<EmpresaDto> CriarAsync(CriarEmpresa comando, CancellationToken ct)
    {
        var empresa = new Empresa(comando.Nome);

        // Se o schema não puder ser criado, a empresa também não é gravada.
        await transacao.ExecutarAsync(async () =>
        {
            await empresas.AdicionarAsync(empresa, ct);
            await provisionador.ProvisionarAsync(empresa.Schema, ct);
        }, ct);

        return ParaDto(empresa);
    }

    public async Task<IReadOnlyList<EmpresaDto>> ListarAsync(CancellationToken ct) =>
        [.. (await empresas.ListarAsync(ct)).Select(ParaDto)];

    private static EmpresaDto ParaDto(Empresa e) => new(e.Id, e.Nome, e.Schema.Nome);
}
