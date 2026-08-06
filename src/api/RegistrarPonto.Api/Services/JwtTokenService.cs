using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Application.Interfaces;
using RegistrarPonto.Api.Configuration;

namespace RegistrarPonto.Api.Services;

/// <summary>
/// Geração e validação de tokens JWT.
/// </summary>
public sealed class JwtTokenService : IGeradorTokenJwt
{
    private readonly JwtSettings _settings;

    public JwtTokenService(IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;
    }

    public string GerarToken(string cpf, string cnpj, Guid deviceId)
    {
        var cpfNormalizado = DocumentoNormalizer.SomenteDigitos(cpf);
        var cnpjNormalizado = DocumentoNormalizer.SomenteDigitos(cnpj);

        var claims = new[]
        {
            new Claim("cpf", cpfNormalizado),
            new Claim("cnpj", cnpjNormalizado),
            new Claim("deviceId", deviceId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_settings.ExpirationMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public bool RequisicaoCorrespondeAoToken(string cpf, string cnpj, ClaimsPrincipal empregado)
    {
        var cpfClaim = empregado.FindFirst("cpf")?.Value;
        var cnpjClaim = empregado.FindFirst("cnpj")?.Value;

        return cpfClaim == DocumentoNormalizer.SomenteDigitos(cpf)
            && cnpjClaim == DocumentoNormalizer.SomenteDigitos(cnpj);
    }

    public bool CnpjCorrespondeAoToken(string cnpj, ClaimsPrincipal empregado)
    {
        var cnpjClaim = empregado.FindFirst("cnpj")?.Value;
        return cnpjClaim == DocumentoNormalizer.SomenteDigitos(cnpj);
    }

    public (string Cpf, string Cnpj)? ObterCredenciaisDoToken(ClaimsPrincipal empregado)
    {
        var cpf = empregado.FindFirst("cpf")?.Value;
        var cnpj = empregado.FindFirst("cnpj")?.Value;

        if (string.IsNullOrWhiteSpace(cpf) || string.IsNullOrWhiteSpace(cnpj))
        {
            return null;
        }

        return (cpf, cnpj);
    }
}

