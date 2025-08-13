using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libros.Dominio.Entidades
{
    public class Compra
    {
        public string IdCompraGuid { get; set; }
        public int LibroId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal PrecioFinal { get; set; }
        public DateTime FechaCompra { get; set; }
    }
}
