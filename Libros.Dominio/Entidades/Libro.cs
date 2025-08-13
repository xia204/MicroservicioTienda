using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libros.Dominio.Entidades
{
    public class Libro
    {
        public string LibroGuid { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public string Autor { get; set; }
        public decimal Precio { get; set; }
    }
}
