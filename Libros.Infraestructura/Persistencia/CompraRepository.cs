using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Libros.Dominio.Entidades;
using Libros.Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Libros.Infraestructura.Persistencia
{
    public class CompraRepository : ICompraRepository
    {
        private readonly TiendaDbContext _context;

        public CompraRepository(TiendaDbContext context)
        {
            _context = context;
        }

        public async Task<Compra?> GetByIdAsync(int id)
            => await _context.Compras.Include(c => c.Libro).FirstOrDefaultAsync(c => c.Id == id);

        public async Task<IEnumerable<Compra>> GetAllAsync()
            => await _context.Compras.Include(c => c.Libro).ToListAsync();

        public async Task AddAsync(Compra compra)
        {
            _context.Compras.Add(compra);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Compra compra)
        {
            _context.Compras.Update(compra);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var compra = await _context.Compras.FindAsync(id);
            if (compra != null)
            {
                _context.Compras.Remove(compra);
                await _context.SaveChangesAsync();
            }
        }
    }
}
