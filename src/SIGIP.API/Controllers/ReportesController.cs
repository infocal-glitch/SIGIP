using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGIP.Application.Common.Interfaces;

namespace SIGIP.API.Controllers;

/// <summary>
/// Reportes de inventario en PDF y Excel. Ambos endpoints aceptan los mismos
/// filtros opcionales (areaId, categoriaId), cubriendo inventario general,
/// por área o por categoría con el mismo servicio.
/// </summary>
[ApiController]
[Route("api/reportes")]
[Authorize]
public class ReportesController : ControllerBase
{
    private readonly IReporteInventarioService _reportes;

    public ReportesController(IReporteInventarioService reportes) => _reportes = reportes;

    [HttpGet("inventario/pdf")]
    [Produces("application/pdf")]
    public async Task<IActionResult> InventarioPdf([FromQuery] Guid? areaId, [FromQuery] Guid? categoriaId, CancellationToken ct)
    {
        var bytes = await _reportes.GenerarPdfAsync(areaId, categoriaId, ct);
        return File(bytes, "application/pdf", $"inventario-{DateTime.Now:yyyyMMdd-HHmm}.pdf");
    }

    [HttpGet("inventario/excel")]
    [Produces("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    public async Task<IActionResult> InventarioExcel([FromQuery] Guid? areaId, [FromQuery] Guid? categoriaId, CancellationToken ct)
    {
        var bytes = await _reportes.GenerarExcelAsync(areaId, categoriaId, ct);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"inventario-{DateTime.Now:yyyyMMdd-HHmm}.xlsx");
    }
}
