using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using proyectoAPICatalogoW.Data;
using proyectoAPICatalogoW.Dtos;
using proyectoAPICatalogoW.Models;

namespace proyectoAPICatalogoW.Services;

public interface IAuthService
{
    Task<LoginRespuestaDto?> LoginAsync(LoginDto dto);
}

public class AuthService : IAuthService
{
    private static readonly Lazy<string> HashFicticio = new(() =>
        new PasswordHasher<Jugador>().HashPassword(new Jugador(), Guid.NewGuid().ToString()));

    private readonly AppDbContext _db;
    private readonly IPasswordHasher<Jugador> _hasher;
    private readonly ITokenService _tokens;
    private readonly ILogger<AuthService> _logger;

    public AuthService(AppDbContext db, IPasswordHasher<Jugador> hasher, ITokenService tokens, ILogger<AuthService> logger)
    {
        _db = db;
        _hasher = hasher;
        _tokens = tokens;
        _logger = logger;
    }

    public async Task<LoginRespuestaDto?> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var jugador = await _db.Jugadores.FirstOrDefaultAsync(j => j.Email == email);

        if (jugador is null)
        {
            _hasher.VerifyHashedPassword(new Jugador(), HashFicticio.Value, dto.Password);
            _logger.LogWarning("Login fallido para {Email}: el jugador no existe", Enmascarar(email));
            return null;
        }

        var resultado = _hasher.VerifyHashedPassword(jugador, jugador.PasswordHash, dto.Password);
        if (resultado == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Login fallido para el jugador {JugadorId}: contraseña incorrecta", jugador.Id);
            return null;
        }

        if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
        {
            jugador.PasswordHash = _hasher.HashPassword(jugador, dto.Password);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Se actualizó el hash de contraseña del jugador {JugadorId}", jugador.Id);
        }

        _logger.LogInformation("Login correcto para el jugador {JugadorId}", jugador.Id);
        var (token, expira) = _tokens.Generar(jugador);

        return new LoginRespuestaDto
        {
            Token = token,
            Expira = expira,
            Nombre = jugador.Nombre,
            Rol = jugador.Rol
        };
    }

    private static string Enmascarar(string email)
    {
        var arroba = email.IndexOf('@');
        return arroba <= 0 ? "***" : $"{email[0]}***{email[arroba..]}";
    }
}
