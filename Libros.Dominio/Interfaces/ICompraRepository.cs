using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Libros.Dominio.Entidades;

namespace Libros.Dominio.Interfaces
{
    public interface ICompraRepository
    {
        Task<Compra?> GetByIdAsync(int id);
        Task<IEnumerable<Compra>> GetAllAsync();
        Task AddAsync(Compra compra);
        Task UpdateAsync(Compra compra);
        Task DeleteAsync(int id);
    }
}
