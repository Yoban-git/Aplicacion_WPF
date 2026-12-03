using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace App_Escritorio1.Data
{
    public interface IDbConnectionFactory
    {
        IDbConnection CrearConexion();
    }
}
