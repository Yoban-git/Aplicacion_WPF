using App_Escritorio1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace App_Escritorio1.Services
{
    public interface IExcelService
    {
        void ExportarFacturas(IReadOnlyList<Factura> facturas, DateTime desde, DateTime hasta, string ruta);
    }
}
