using MultiTenancy.Application.Comum;
using MultiTenancy.Domain.Comum;
using MultiTenancy.Domain.Empresas;
using MultiTenancy.Domain.Usuarios;

namespace MultiTenancy.Application.Usuarios;

public record CadastrarUsuario(string? Nome, string? Email, string? Senha, Guid EmpresaId);

public record UsuarioDto(Guid Id, string Nome, string Email, Guid EmpresaId);

public class UsuarioService(IUsuarioRepository usuarios, IEmpresaRepository empresas, IHashSenha hash)
{
    public const int SenhaTamanhoMinimo = 8;

    public async Task<UsuarioDto> CadastrarAsync(CadastrarUsuario comando, CancellationToken ct)
    {
        var email = new Email(comando.Email);

        if (string.IsNullOrWhiteSpace(comando.Senha) || comando.Senha.Length < SenhaTamanhoMinimo)
            throw new DomainException($"Senha deve ter no mínimo {SenhaTamanhoMinimo} caracteres.");

        var usuario = new Usuario(comando.Nome, email, hash.Gerar(comando.Senha), comando.EmpresaId);

        if (!await empresas.ExisteAsync(comando.EmpresaId, ct))
            throw new NaoEncontradoException("Empresa não encontrada.");

        // Email repetido é barrado pelo índice único do banco (ConflitoException).
        await usuarios.AdicionarAsync(usuario, ct);
        return ParaDto(usuario);
    }

    public async Task<IReadOnlyList<UsuarioDto>> FiltrarAsync(FiltroUsuario filtro, CancellationToken ct) =>
        [.. (await usuarios.FiltrarAsync(filtro, ct)).Select(ParaDto)];

    private static UsuarioDto ParaDto(Usuario u) => new(u.Id, u.Nome, u.Email.Valor, u.EmpresaId);
}
