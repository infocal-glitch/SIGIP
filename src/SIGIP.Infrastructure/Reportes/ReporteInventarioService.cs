using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SIGIP.Application.Common.Interfaces;
using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Infrastructure.Reportes;

/// <summary>
/// Implementación con QuestPDF (PDF) y ClosedXML (Excel). Ambos formatos
/// aceptan los mismos filtros opcionales: por Área y/o por Categoría,
/// cubriendo "inventario por área", "por categoría" y "general" (sin filtros).
/// </summary>
public class ReporteInventarioService : IReporteInventarioService
{
    private readonly IUnitOfWork _uow;

    public ReporteInventarioService(IUnitOfWork uow)
    {
        _uow = uow;
        QuestPDF.Settings.License = LicenseType.Community;
    }

    private async Task<List<Bien>> ObtenerBienesFiltradosAsync(Guid? areaId, Guid? categoriaId, CancellationToken ct)
    {
        var bienes = await _uow.Bienes.GetAllAsync(ct);
        var filtrados = bienes.AsEnumerable();

        if (areaId.HasValue) filtrados = filtrados.Where(b => b.AreaId == areaId.Value);
        if (categoriaId.HasValue) filtrados = filtrados.Where(b => b.CategoriaId == categoriaId.Value);

        return filtrados.ToList();
    }

    public async Task<byte[]> GenerarPdfAsync(Guid? areaId, Guid? categoriaId, CancellationToken ct = default)
    {
        var bienes = await ObtenerBienesFiltradosAsync(areaId, categoriaId, ct);

        var documento = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Text("SIGIP · Reporte de Inventario Patrimonial")
                    .FontSize(16).Bold();

                page.Content().PaddingTop(15).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(2);  // Código
                        columns.RelativeColumn(4);  // Nombre
                        columns.RelativeColumn(3);  // Nº de serie
                        columns.RelativeColumn(2);  // Valor
                        columns.RelativeColumn(2);  // Fecha adquisición
                    });

                    table.Header(header =>
                    {
                        foreach (var titulo in new[] { "Código", "Nombre", "Nº de serie", "Valor (Bs)", "Adquisición" })
                            header.Cell().Border(1).Padding(4).Text(titulo).Bold();
                    });

                    foreach (var bien in bienes)
                    {
                        table.Cell().Border(1).Padding(4).Text(bien.Codigo);
                        table.Cell().Border(1).Padding(4).Text(bien.Nombre);
                        table.Cell().Border(1).Padding(4).Text(bien.NumeroSerie ?? "—");
                        table.Cell().Border(1).Padding(4).Text(bien.ValorAdquisicion?.ToString("N2") ?? "—");
                        table.Cell().Border(1).Padding(4).Text(bien.FechaAdquisicion?.ToString("dd/MM/yyyy") ?? "—");
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Generado el ");
                    x.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm")).Bold();
                    x.Span($" · {bienes.Count} bien(es)");
                });
            });
        });

        return documento.GeneratePdf();
    }

    public async Task<byte[]> GenerarExcelAsync(Guid? areaId, Guid? categoriaId, CancellationToken ct = default)
    {
        var bienes = await ObtenerBienesFiltradosAsync(areaId, categoriaId, ct);

        using var workbook = new XLWorkbook();
        var hoja = workbook.Worksheets.Add("Inventario");

        var encabezados = new[] { "Código", "Nombre", "Nº de serie", "Valor adquisición", "Fecha adquisición", "Observaciones" };
        for (int i = 0; i < encabezados.Length; i++)
        {
            hoja.Cell(1, i + 1).Value = encabezados[i];
            hoja.Cell(1, i + 1).Style.Font.Bold = true;
            hoja.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#0EA5E9");
            hoja.Cell(1, i + 1).Style.Font.FontColor = XLColor.White;
        }

        int fila = 2;
        foreach (var bien in bienes)
        {
            hoja.Cell(fila, 1).Value = bien.Codigo;
            hoja.Cell(fila, 2).Value = bien.Nombre;
            hoja.Cell(fila, 3).Value = bien.NumeroSerie ?? "";
            hoja.Cell(fila, 4).Value = bien.ValorAdquisicion ?? 0;
            hoja.Cell(fila, 5).Value = bien.FechaAdquisicion?.ToString("dd/MM/yyyy") ?? "";
            hoja.Cell(fila, 6).Value = bien.Observaciones ?? "";
            fila++;
        }

        hoja.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
