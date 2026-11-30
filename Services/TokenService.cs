using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using proyectoAPICatalogoW.Configuracion;
using proyectoAPICatalogoW.Models;

namespace proyectoAPICatalogoW.Services;

public interface ITokenService
{
    (string Token, DateTime Expira) Generar(Jugador jugador);
}

public class TokenService : ITokenService
{
    private readonly JwtOpciones _opciones;
    private readonly SigningCredentials _credenciales;
    private readonly JsonWebTokenHandler _manejador = new();

    public TokenService(IOptions<JwtOpciones> opciones)
    {
        _opciones = opciones.Value;
        _credenciales = new SigningCredentials(
            new SymmetricSecurityKey(_opciones.ObtenerBytesClave()),
            SecurityAlgorithms.HmacSha256);
    }

    public (string Token, DateTime Expira) Generar(Jugador jugador)
    {
        var expira = DateTime.UtcNow.AddMinutes(_opciones.MinutosExpiracion);

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, jugador.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, jugador.Email),
                new Claim("name", jugador.Nombre),
                new Claim("role", jugador.Rol)
            }),
            Expires = expira,
            Issuer = _opciones.Emisor,
            Audience = _opciones.Audiencia,
            SigningCredentials = _credenciales
        };

        return (_manejador.CreateToken(descriptor), expira);
    }
}
