using MultiTenancy.Application.Comum;

namespace MultiTenancy.Infrastructure.Global;

internal class TransacaoGlobal(GlobalDbContext db) : ITransacaoGlobal
{
    public async Task ExecutarAsync(Func<Task> acao, CancellationToken ct)
    {
        // Sem commit, o descarte da transação desfaz tudo.
        await using var transacao = await db.Database.BeginTransactionAsync(ct);
        await acao();
        await transacao.CommitAsync(ct);
    }
}
