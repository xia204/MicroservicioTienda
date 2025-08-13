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
    public class AutorRepository : IAutorRepository
    {
        private readonly TiendaDbContext _context;

        public AutorRepository(TiendaDbContext context)
        {
            _context = context;
        }

        public async Task<Autor?> GetByIdAsync(string AutorGuid)
            => await _context.Autores.FindAsync(AutorGuid);

        public async Task<IEnumerable<Autor>> GetAllAsync()
            => await _context.Autores.ToListAsync();

        public async Task AddAsync(Autor autor)
        {
            _context.Autores.Add(autor);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Autor autor)
        {
            _context.Autores.Update(autor);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string AutorGuid)
        {
            var autor = await _context.Autores.FindAsync(AutorGuid);
            if (autor != null)
            {
                _context.Autores.Remove(autor);
                await _context.SaveChangesAsync();
            }
        }

        public Task<Autor?> GetByIdAsync(string AutorGuid)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(string AutorGuid)
        {
            throw new NotImplementedException();
        }
    }
}
