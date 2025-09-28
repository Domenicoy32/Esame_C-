
using Microsoft.EntityFrameworkCore;
using Progetto_Libro.DataContext; // Sostituisci con il tuo namespace del DbContext
using Progetto_Libro.Models;

namespace Progetto_Libro.Repositories

    {
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly LibreriaDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(LibreriaDbContext context)
        {


            {
                _context = context;
                _dbSet = context.Set<T>();

            }
        }
               
            

          
            public async Task AddAsync(T entity)
            {
                await _dbSet.AddAsync(entity);
                await _context.SaveChangesAsync();
            }

            // READ SINGLE
            public async Task<T?> GetByIdAsync(int id)
            {
                return await _dbSet.FindAsync(id);
            }

            // READ ALL
            public async Task<IEnumerable<T>> GetAllAsync()
            {
                return await _dbSet.ToListAsync();
            }

            // UPDATE
            public async Task UpdateAsync(T entity)
            {
                // Collega l'entità al contesto e la marca come modificata
                _context.Entry(entity).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }

            // DELETE
            public async Task DeleteAsync(int id)
            {
                var entity = await _dbSet.FindAsync(id);
                if (entity != null)
                {
                    _dbSet.Remove(entity);
                    await _context.SaveChangesAsync();
                }
            }
        }
    }

