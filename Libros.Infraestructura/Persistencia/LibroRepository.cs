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
    public class LibroRepository : ILibroRepository
    {
        private readonly TiendaDbContext _context;

        public LibroRepository(TiendaDbContext context)
        {
            _context = context;
        }

        public async Task<Libro?> GetByIdAsync(string LibroGuid)
            => await _context.Libros.Include(l => l.Autor).FirstOrDefaultAsync(l => l.Id == LibroGuid);

        public async Task<IEnumerable<Libro>> GetAllAsync()
            => await _context.Libros.Include(l => l.Autor).ToListAsync();

        public async Task AddAsync(Libro libro)
        {
            _context.Libros.Add(libro);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Libro libro)
        {
            _context.Libros.Update(libro);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string LibroGuid)
        {
            var libro = await _context.Libros.FindAsync(LibroGuid);
            if (libro != null)
            {
                _context.Libros.Remove(libro);
                await _context.SaveChangesAsync();
            }
        }

        public Task<Libro?> GetByIdAsync(string LibroGuid)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(string LibroGuid)
        {
            throw new NotImplementedException();
        }
    }
}
