using Microsoft.EntityFrameworkCore;
using MultiTenancy.Domain.Empresas;

namespace MultiTenancy.Infrastructure.Global;

internal class EmpresaRepository(GlobalDbContext db) : IEmpresaRepository
{
    public async Task AdicionarAsync(Empresa empresa, CancellationToken ct)
    {
        db.Empresas.Add(empresa);
        await db.SaveChangesAsync(ct);
    }

    public Task<bool> ExisteAsync(Guid id, CancellationToken ct) => db.Empresas.AnyAsync(e => e.Id == id, ct);

    public async Task<IReadOnlyList<Empresa>> ListarAsync(CancellationToken ct) =>
        await db.Empresas.AsNoTracking().OrderBy(e => e.Nome).ToListAsync(ct);
}
