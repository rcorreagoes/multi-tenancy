using Microsoft.EntityFrameworkCore;
using MultiTenancy.Domain.Produtos;

namespace MultiTenancy.Infrastructure.Tenant;

internal class ProdutoRepository(TenantDbContext db) : IProdutoRepository
{
    public async Task<IReadOnlyList<Produto>> ListarAsync(CancellationToken ct) =>
        await db.Produtos.AsNoTracking().OrderBy(p => p.Id).ToListAsync(ct);

    public Task<Produto?> ObterAsync(int id, CancellationToken ct) =>
        db.Produtos.SingleOrDefaultAsync(p => p.Id == id, ct);

    public async Task AdicionarAsync(Produto produto, CancellationToken ct)
    {
        db.Produtos.Add(produto);
        await db.SaveChangesAsync(ct);
    }

    public Task AtualizarAsync(Produto produto, CancellationToken ct) => db.SaveChangesAsync(ct);

    public async Task RemoverAsync(Produto produto, CancellationToken ct)
    {
        db.Produtos.Remove(produto);
        await db.SaveChangesAsync(ct);
    }
}
