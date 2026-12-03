using App_Escritorio1.Models;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Text;

namespace App_Escritorio1.Services
{
    public class ExcelService : IExcelService
    {
        public void ExportarFacturas(IReadOnlyList<Factura> facturas, DateTime desde, DateTime hasta, string ruta)
        {
            using var libro = new XLWorkbook();
            var hoja = libro.Worksheets.Add("Facturas");

            // Título
            hoja.Cell("A1").Value = "Reporte de facturas - Chinook";
            hoja.Cell("A1").Style.Font.Bold = true;
            hoja.Cell("A1").Style.Font.FontSize = 14;
            hoja.Cell("A2").Value = $"Periodo: {desde:dd/MM/yyyy} al {hasta:dd/MM/yyyy}";

            // Encabezados (fila 4)
            string[] encabezados = { "Factura", "Cliente", "País", "Fecha", "Total" };
            for (int i = 0; i < encabezados.Length; i++)
                hoja.Cell(4, i + 1).Value = encabezados[i];

            var rangoEncabezado = hoja.Range(4, 1, 4, 5);
            rangoEncabezado.Style.Font.Bold = true;
            rangoEncabezado.Style.Font.FontColor = XLColor.White;
            rangoEncabezado.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");

            // Datos (desde la fila 5)
            int fila = 5;
            foreach (var f in facturas)
            {
                hoja.Cell(fila, 1).Value = f.FacturaId;
                hoja.Cell(fila, 2).Value = f.Cliente;
                hoja.Cell(fila, 3).Value = f.Pais;
                hoja.Cell(fila, 4).Value = f.Fecha;
                hoja.Cell(fila, 5).Value = f.Total;
                fila++;
            }

            int ultimaFila = fila - 1;

            // Formatos
            hoja.Range(5, 4, ultimaFila, 4).Style.DateFormat.Format = "dd/MM/yyyy";
            hoja.Range(5, 5, ultimaFila, 5).Style.NumberFormat.Format = "$#,##0.00";

            // Fila de total con fórmula
            hoja.Cell(fila, 4).Value = "Total";
            hoja.Cell(fila, 4).Style.Font.Bold = true;
            hoja.Cell(fila, 5).FormulaA1 = $"SUM(E5:E{ultimaFila})";
            hoja.Cell(fila, 5).Style.Font.Bold = true;
            hoja.Cell(fila, 5).Style.NumberFormat.Format = "$#,##0.00";

            // Filtros automáticos y ajuste de columnas
            hoja.Range(4, 1, ultimaFila, 5).SetAutoFilter();
            hoja.SheetView.FreezeRows(4);
            hoja.Columns().AdjustToContents();

            libro.SaveAs(ruta);
        }
    }
}
