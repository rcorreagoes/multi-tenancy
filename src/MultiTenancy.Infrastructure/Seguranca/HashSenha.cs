using Microsoft.AspNetCore.Identity;
using MultiTenancy.Application.Comum;

namespace MultiTenancy.Infrastructure.Seguranca;

internal class HashSenha : IHashSenha
{
    private static readonly object Usuario = new();
    private readonly PasswordHasher<object> _hasher = new();

    public string Gerar(string senha) => _hasher.HashPassword(Usuario, senha);

    public bool Verificar(string hash, string senha) =>
        _hasher.VerifyHashedPassword(Usuario, hash, senha) != PasswordVerificationResult.Failed;
}
