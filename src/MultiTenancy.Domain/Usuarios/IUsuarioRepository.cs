namespace MultiTenancy.Domain.Usuarios;

public record FiltroUsuario(string? Nome, string? Email, Guid? EmpresaId);

public interface IUsuarioRepository
{
    Task AdicionarAsync(Usuario usuario, CancellationToken ct);
    Task<Usuario?> ObterPorEmailAsync(Email email, CancellationToken ct);
    Task<IReadOnlyList<Usuario>> FiltrarAsync(FiltroUsuario filtro, CancellationToken ct);
}
