namespace SIGIP.Application.Common.Interfaces;

public record BackupInfoDto(string NombreArchivo, DateTime FechaCreacion, long TamanoBytes);

/// <summary>
/// Copias de seguridad de la base de datos. La implementación (Infrastructure)
/// usa pg_dump/pg_restore de PostgreSQL vía línea de comandos; Application solo
/// conoce el contrato, para poder cambiar de proveedor de backups sin tocarlo.
/// </summary>
public interface IBackupService
{
    Task<BackupInfoDto> CrearBackupAsync(CancellationToken ct = default);
    Task<IReadOnlyList<BackupInfoDto>> ListarBackupsAsync(CancellationToken ct = default);
    Task<byte[]> DescargarBackupAsync(string nombreArchivo, CancellationToken ct = default);
    Task RestaurarBackupAsync(string nombreArchivo, CancellationToken ct = default);
    Task EliminarBackupAsync(string nombreArchivo, CancellationToken ct = default);
}
