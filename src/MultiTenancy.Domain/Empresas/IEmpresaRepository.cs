namespace MultiTenancy.Domain.Empresas;

public interface IEmpresaRepository
{
    Task AdicionarAsync(Empresa empresa, CancellationToken ct);
    Task<bool> ExisteAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Empresa>> ListarAsync(CancellationToken ct);
}
