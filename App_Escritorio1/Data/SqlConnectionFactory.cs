using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace App_Escritorio1.Data
{
    public class SqlConnectionFactory : IDbConnectionFactory
    {
        private readonly string _cadena;
        public SqlConnectionFactory(string cadena) => _cadena = cadena;
        public IDbConnection CrearConexion()
        {
            return new SqlConnection(_cadena);
        }
    }
}
