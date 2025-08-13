using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Libros.Dominio.Entidades;

namespace Libros.Dominio.Interfaces
{
    public interface ILibroRepository
    {
        Task<Libro?> GetByIdAsync(string LibroGuid);
        Task<IEnumerable<Libro>> GetAllAsync();
        Task AddAsync(Libro libro);
        Task UpdateAsync(Libro libro);
        Task DeleteAsync(string LibroGuid);
    }
}
