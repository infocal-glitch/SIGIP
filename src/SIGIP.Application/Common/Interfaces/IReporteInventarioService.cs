namespace SIGIP.Application.Common.Interfaces;

/// <summary>
/// Genera reportes de inventario en PDF y Excel. La implementación vive en
/// Infrastructure (QuestPDF / ClosedXML) para no acoplar la capa Application
/// a librerías de formato de archivo — Application solo conoce el contrato.
/// </summary>
public interface IReporteInventarioService
{
    Task<byte[]> GenerarPdfAsync(Guid? areaId, Guid? categoriaId, CancellationToken ct = default);
    Task<byte[]> GenerarExcelAsync(Guid? areaId, Guid? categoriaId, CancellationToken ct = default);
}
