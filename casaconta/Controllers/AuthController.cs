
using casaconta.Data;
using casaconta.DTOs;
using casaconta.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace casaconta.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(
        AppDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    // CADASTRO
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDTO dto)
    {
        bool emailExiste = await _context.Usuarios
            .AnyAsync(u => u.Email == dto.Email);

        if (emailExiste)
        {
            return BadRequest(new
            {
                mensagem = "Este e-mail já está cadastrado."
            });
        }

        var usuario = new Usuario
        {
            Nome = dto.Nome.Trim(),
            Email = dto.Email.Trim(),
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
            Perfil = "Cliente"
        };

        _context.Usuarios.Add(usuario);

        await _context.SaveChangesAsync();

        return StatusCode(201, new
        {
            mensagem = "Usuário cadastrado com sucesso!",
            usuario.Id,
            usuario.Nome,
            usuario.Email,
            usuario.Perfil
        });
    }

    // LOGIN
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO dto)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (usuario == null ||
            !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.SenhaHash))
        {
            return Unauthorized(new
            {
                mensagem = "E-mail ou senha incorretos."
            });
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Perfil)
        };

        var chave = _configuration["Jwt:Key"];

        if (string.IsNullOrEmpty(chave) || chave.Length < 32)
        {
            return StatusCode(500, new
            {
                mensagem = "Chave JWT inválida na configuração."
            });
        }

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(chave)
        );

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: credentials
        );

        var tokenGerado = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return Ok(new
        {
            mensagem = "Login realizado com sucesso!",
            token = tokenGerado,
            usuario = new
            {
                usuario.Id,
                usuario.Nome,
                usuario.Email,
                usuario.Perfil
            }
        });
    }
}
