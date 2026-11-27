using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BibliotecaApi.Application.DTOs;
using BibliotecaApi.Infrastructure.Data;
using BibliotecaApi.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BibliotecaApi.Controllers;

[ApiController]
[Route("auth")]
public class AutenticacionController(
    IConfiguration configuration,
    BibliotecaDbContext contexto) : ControllerBase
{
    [HttpPost("token")]
    public ActionResult<TokenDto> CrearToken(SolicitarTokenDto solicitud)
    {
        var usuario = contexto.Usuarios.SingleOrDefault(u =>
            u.NombreUsuario == solicitud.Usuario && u.Activo);

        if (usuario is null || !PasswordHasher.Verify(solicitud.Clave, usuario.ClaveHash))
        {
            return Unauthorized(new { mensaje = "Credenciales inválidas." });
        }

        var rol = usuario.Rol;

        var expiraEn = DateTime.UtcNow.AddHours(1);
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, solicitud.Usuario),
            new Claim(ClaimTypes.Role, rol)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: expiraEn,
            signingCredentials: credentials);

        return Ok(new TokenDto(new JwtSecurityTokenHandler().WriteToken(token), rol, expiraEn));
    }
}
