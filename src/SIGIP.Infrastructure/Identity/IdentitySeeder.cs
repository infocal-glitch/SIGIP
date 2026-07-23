using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using SIGIP.Application.Common.Constants;

namespace SIGIP.Infrastructure.Identity;

/// <summary>
/// Crea el rol "Administrador" (con todos los permisos) y un primer usuario
/// administrador si la base de datos está vacía. Se ejecuta una vez al
/// iniciar la API (ver Program.cs) — evita depender de scripts SQL manuales.
/// </summary>
public static class IdentitySeeder
{
    public static async Task SembrarAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = services.GetRequiredService<UserManager<SigipUser>>();

        const string rolAdmin = "Administrador";
        if (!await roleManager.RoleExistsAsync(rolAdmin))
        {
            var rol = new IdentityRole<Guid> { Name = rolAdmin };
            await roleManager.CreateAsync(rol);
            foreach (var permiso in PermisosCatalogo.Todos())
                await roleManager.AddClaimAsync(rol, new Claim(PermisosCatalogo.TipoClaim, permiso));
        }

        const string emailAdmin = "admin@infocal.edu.bo";
        if (await userManager.FindByEmailAsync(emailAdmin) is null)
        {
            var admin = new SigipUser
            {
                UserName = emailAdmin,
                Email = emailAdmin,
                Nombres = "Administrador",
                Apellidos = "SIGIP",
                EmailConfirmed = true
            };
            // Contraseña temporal — el sistema debe forzar su cambio en el primer ingreso (Fase de pulido final).
            var resultado = await userManager.CreateAsync(admin, "Sigip2026!");
            if (resultado.Succeeded)
                await userManager.AddToRoleAsync(admin, rolAdmin);
        }
    }
}
