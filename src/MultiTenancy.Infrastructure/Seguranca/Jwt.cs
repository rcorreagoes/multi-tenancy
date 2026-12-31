using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using MultiTenancy.Application.Comum;
using MultiTenancy.Domain.Usuarios;

namespace MultiTenancy.Infrastructure.Seguranca;

public record JwtOptions(string Chave, string Emissor, int MinutosValidade)
{
    public SymmetricSecurityKey ChaveSimetrica => new(Encoding.UTF8.GetBytes(Chave));
}

public static class ClaimsToken
{
    public const string EmpresaId = "empresa_id";
}

internal class GeradorToken(JwtOptions options) : IGeradorToken
{
    public TokenAcesso Gerar(Usuario usuario)
    {
        var expiraEm = DateTime.UtcNow.AddMinutes(options.MinutosValidade);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = options.Emissor,
            Audience = options.Emissor,
            Expires = expiraEm,
            SigningCredentials = new(options.ChaveSimetrica, SecurityAlgorithms.HmacSha256),
            Subject = new ClaimsIdentity(
            [
                new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, usuario.Email.Valor),
                new(ClaimsToken.EmpresaId, usuario.EmpresaId.ToString())
            ])
        });

        return new TokenAcesso(token, expiraEm);
    }
}
