using App_Escritorio1.Models;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace App_Escritorio1.Data.Repositories
{
    public class FacturaRepository : IFacturaRepository
    {
        private readonly IDbConnectionFactory _factory;
        public FacturaRepository(IDbConnectionFactory factory) => _factory = factory;
        public async Task<IEnumerable<string>> ObtenerPaisesAsync()
        {
            using var conexion = _factory.CrearConexion();

            return await conexion.QueryAsync<string>(
                "dbo.usp_Pais_Listar",
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<Factura>> ObtenerPorFechaAsync(DateTime desde, DateTime hasta, string? pais)
        {
            using var conexion = _factory.CrearConexion();

            return await conexion.QueryAsync<Factura>(
                "dbo.usp_Factura_ObtenerPorFecha",
                new { Desde = desde, Hasta = hasta, Pais = pais },
                commandType: CommandType.StoredProcedure,
                commandTimeout: 60);
        }
    }
}
