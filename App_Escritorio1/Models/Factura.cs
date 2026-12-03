using System;
using System.Collections.Generic;
using System.Text;

namespace App_Escritorio1.Models
{
    public class Factura
    {
        public int FacturaId { get; set; }
        public string Cliente { get; set; } = "";
        public string Pais { get; set; } = "";
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
    }
}
