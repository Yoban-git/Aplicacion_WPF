using App_Escritorio1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace App_Escritorio1.Data.Repositories
{
    public interface IFacturaRepository
    {
        Task<IEnumerable<string>> ObtenerPaisesAsync();
        Task<IEnumerable<Factura>> ObtenerPorFechaAsync(DateTime desde, DateTime hasta, string? pais);
    }
}
