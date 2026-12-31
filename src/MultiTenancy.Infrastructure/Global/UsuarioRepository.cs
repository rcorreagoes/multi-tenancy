using Microsoft.EntityFrameworkCore;
using MultiTenancy.Domain.Usuarios;

namespace MultiTenancy.Infrastructure.Global;

internal class UsuarioRepository(GlobalDbContext db) : IUsuarioRepository
{
    public async Task AdicionarAsync(Usuario usuario, CancellationToken ct)
    {
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync(ct);
    }

    public Task<Usuario?> ObterPorEmailAsync(Email email, CancellationToken ct) =>
        db.Usuarios.AsNoTracking().SingleOrDefaultAsync(u => u.Email == email, ct);

    public async Task<IReadOnlyList<Usuario>> FiltrarAsync(FiltroUsuario filtro, CancellationToken ct)
    {
        var consulta = db.Usuarios.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtro.Nome))
        {
            var nome = filtro.Nome.Trim().ToLowerInvariant();
            consulta = consulta.Where(u => u.Nome.ToLower().Contains(nome));
        }

        if (!string.IsNullOrWhiteSpace(filtro.Email))
        {
            // O cast faz o EF tratar a coluna convertida como texto.
            var email = filtro.Email.Trim().ToLowerInvariant();
            consulta = consulta.Where(u => ((string)(object)u.Email).Contains(email));
        }

        if (filtro.EmpresaId is { } empresaId)
            consulta = consulta.Where(u => u.EmpresaId == empresaId);

        return await consulta.OrderBy(u => u.Nome).ThenBy(u => u.Id).ToListAsync(ct);
    }
}
