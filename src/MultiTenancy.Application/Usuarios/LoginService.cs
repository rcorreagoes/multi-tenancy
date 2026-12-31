using MultiTenancy.Application.Comum;
using MultiTenancy.Domain.Comum;
using MultiTenancy.Domain.Usuarios;

namespace MultiTenancy.Application.Usuarios;

public record Login(string? Email, string? Senha);

public class LoginService(IUsuarioRepository usuarios, IHashSenha hash, IGeradorToken tokens)
{
    /// <returns>O token, ou <c>null</c> se email ou senha não conferem.</returns>
    public async Task<TokenAcesso?> EntrarAsync(Login comando, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(comando.Email) || string.IsNullOrEmpty(comando.Senha))
            throw new DomainException("Email e senha são obrigatórios.");

        var usuario = await usuarios.ObterPorEmailAsync(new Email(comando.Email), ct);

        return usuario is not null && hash.Verificar(usuario.SenhaHash, comando.Senha)
            ? tokens.Gerar(usuario)
            : null;
    }
}
