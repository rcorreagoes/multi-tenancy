using MultiTenancy.Domain.Empresas;
using MultiTenancy.Domain.Usuarios;

namespace MultiTenancy.Application.Comum;

/// <summary>Tenant da requisição atual.</summary>
public interface ITenantAtual
{
    SchemaTenant Schema { get; }
}

/// <summary>Cria (ou atualiza) o schema de uma empresa e suas tabelas.</summary>
public interface IProvisionadorTenant
{
    Task ProvisionarAsync(SchemaTenant schema, CancellationToken ct);
}

/// <summary>Executa a ação em uma transação da base global.</summary>
public interface ITransacaoGlobal
{
    Task ExecutarAsync(Func<Task> acao, CancellationToken ct);
}

public interface IHashSenha
{
    string Gerar(string senha);
    bool Verificar(string hash, string senha);
}

public record TokenAcesso(string Token, DateTime ExpiraEm);

public interface IGeradorToken
{
    TokenAcesso Gerar(Usuario usuario);
}
