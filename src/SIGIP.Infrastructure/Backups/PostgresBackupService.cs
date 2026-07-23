using System.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using SIGIP.Application.Common.Interfaces;
using SIGIP.Application.Common.Exceptions;

namespace SIGIP.Infrastructure.Backups;

/// <summary>
/// Genera y restaura copias de seguridad usando pg_dump / pg_restore (formato
/// custom -Fc, comprimido). Requiere que las herramientas cliente de PostgreSQL
/// estén instaladas en el servidor donde corre la API. Los archivos se guardan
/// fuera de wwwroot para que no queden accesibles públicamente.
/// </summary>
public class PostgresBackupService : IBackupService
{
    private readonly IConfiguration _config;
    private readonly string _carpetaBackups;

    public PostgresBackupService(IConfiguration config, IHostEnvironment env)
    {
        _config = config;
        _carpetaBackups = Path.Combine(env.ContentRootPath, "backups");
        Directory.CreateDirectory(_carpetaBackups);
    }

    private (string host, string port, string db, string user, string password) LeerConexion()
    {
        var cadena = _config.GetConnectionString("DefaultConnection") ?? "";
        var partes = cadena.Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Split('=', 2))
            .Where(p => p.Length == 2)
            .ToDictionary(p => p[0].Trim().ToLowerInvariant(), p => p[1].Trim());

        return (
            partes.GetValueOrDefault("host", "localhost"),
            partes.GetValueOrDefault("port", "5432"),
            partes.GetValueOrDefault("database", "sigip_db"),
            partes.GetValueOrDefault("username", "postgres"),
            partes.GetValueOrDefault("password", "")
        );
    }

    private async Task<int> EjecutarProcesoAsync(string comando, string argumentos, string passwordEnv, CancellationToken ct)
    {
        var psi = new ProcessStartInfo
        {
            FileName = comando,
            Arguments = argumentos,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            UseShellExecute = false
        };
        psi.Environment["PGPASSWORD"] = passwordEnv;

        using var proceso = Process.Start(psi)!;
        await proceso.WaitForExitAsync(ct);
        return proceso.ExitCode;
    }

    public async Task<BackupInfoDto> CrearBackupAsync(CancellationToken ct = default)
    {
        var (host, port, db, user, password) = LeerConexion();
        var nombreArchivo = $"sigip-backup-{DateTime.UtcNow:yyyyMMdd-HHmmss}.dump";
        var rutaCompleta = Path.Combine(_carpetaBackups, nombreArchivo);

        var argumentos = $"-h {host} -p {port} -U {user} -Fc -f \"{rutaCompleta}\" {db}";
        var codigoSalida = await EjecutarProcesoAsync("pg_dump", argumentos, password, ct);

        if (codigoSalida != 0 || !File.Exists(rutaCompleta))
            throw new ValidationException(new[]
            {
                new FluentValidation.Results.ValidationFailure("Backup",
                    "No se pudo generar la copia de seguridad. Verifique que pg_dump esté instalado y accesible.")
            });

        var info = new FileInfo(rutaCompleta);
        return new BackupInfoDto(nombreArchivo, info.CreationTimeUtc, info.Length);
    }

    public Task<IReadOnlyList<BackupInfoDto>> ListarBackupsAsync(CancellationToken ct = default)
    {
        var backups = Directory.GetFiles(_carpetaBackups, "*.dump")
            .Select(f => new FileInfo(f))
            .OrderByDescending(f => f.CreationTimeUtc)
            .Select(f => new BackupInfoDto(f.Name, f.CreationTimeUtc, f.Length))
            .ToList();

        return Task.FromResult<IReadOnlyList<BackupInfoDto>>(backups);
    }

    public async Task<byte[]> DescargarBackupAsync(string nombreArchivo, CancellationToken ct = default)
    {
        var ruta = ValidarRutaSegura(nombreArchivo);
        return await File.ReadAllBytesAsync(ruta, ct);
    }

    public async Task RestaurarBackupAsync(string nombreArchivo, CancellationToken ct = default)
    {
        var ruta = ValidarRutaSegura(nombreArchivo);
        var (host, port, db, user, password) = LeerConexion();

        // --clean --if-exists: sobrescribe el esquema actual. Operación destructiva:
        // el controller exige confirmación explícita antes de llegar aquí.
        var argumentos = $"-h {host} -p {port} -U {user} -d {db} --clean --if-exists \"{ruta}\"";
        var codigoSalida = await EjecutarProcesoAsync("pg_restore", argumentos, password, ct);

        if (codigoSalida != 0)
            throw new ValidationException(new[]
            {
                new FluentValidation.Results.ValidationFailure("Backup", "No se pudo restaurar la copia de seguridad.")
            });
    }

    public Task EliminarBackupAsync(string nombreArchivo, CancellationToken ct = default)
    {
        var ruta = ValidarRutaSegura(nombreArchivo);
        File.Delete(ruta);
        return Task.CompletedTask;
    }

    /// <summary>Evita path traversal: el nombre de archivo solo puede referirse a un
    /// archivo dentro de la carpeta de backups, nunca a una ruta arbitraria del servidor.</summary>
    private string ValidarRutaSegura(string nombreArchivo)
    {
        var nombreLimpio = Path.GetFileName(nombreArchivo);
        var ruta = Path.Combine(_carpetaBackups, nombreLimpio);
        if (!File.Exists(ruta))
            throw new Application.Common.Exceptions.NotFoundException("Backup", nombreArchivo);
        return ruta;
    }
}
