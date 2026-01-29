using PruebaTecnica.Core.Models;
using PruebaTecnica.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica.Data.Repo
{
    public class IncidenciaRepository : IincidenciaRepository
    {
        private readonly AppDbContext _context;

        public IncidenciaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Incidencia> AddAsync(Incidencia obj)
        {
            await _context.AddAsync(obj);
            return obj;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
