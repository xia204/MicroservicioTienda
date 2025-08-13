using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Libros.Dominio.Entidades;

namespace Libros.Dominio.Interfaces
{
    public interface IAutorRepository
    {
        Task<Autor?> GetByIdAsync(string AutorGuid);
        Task<IEnumerable<Autor>> GetAllAsync();
        Task AddAsync(Autor autor);
        Task UpdateAsync(Autor autor);
        Task DeleteAsync(string AutorGuid);
    }
}
