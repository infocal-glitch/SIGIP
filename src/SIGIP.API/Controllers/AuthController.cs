using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Infrastructure.Identity;

namespace SIGIP.API.Controllers;

public record LoginRequest(string Email, string Password);
public record LoginResponse(string Token, string Email, string NombreCompleto, IEnumerable<string> Roles);

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<SigipUser> _userManager;
    private readonly SignInManager<SigipUser> _signInManager;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthController(
        UserManager<SigipUser> userManager,
        SignInManager<SigipUser> signInManager,
        IJwtTokenService jwtTokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenService = jwtTokenService;
    }

    /// <summary>Autentica al usuario y devuelve un JWT válido.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var usuario = await _userManager.FindByEmailAsync(request.Email);
        if (usuario is null || !usuario.Activo)
            return Unauthorized(new { mensaje = "Credenciales inválidas." });

        var resultado = await _signInManager.CheckPasswordSignInAsync(usuario, request.Password, lockoutOnFailure: true);
        if (!resultado.Succeeded)
            return Unauthorized(new { mensaje = "Credenciales inválidas." });

        var roles = await _userManager.GetRolesAsync(usuario);
        var token = await _jwtTokenService.GenerarTokenAsync(usuario, roles);
        var nombreCompleto = $"{usuario.Nombres} {usuario.Apellidos}".Trim();

        return Ok(new LoginResponse(token, usuario.Email!, nombreCompleto, roles));
    }
}
