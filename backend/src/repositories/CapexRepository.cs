using backend.src.config;
using backend.src.models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.src.repositories
{
    public class CapexRepository : ICapexRepository
    {
        private readonly ApplicationDbContext _context;
        public CapexRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public async Task<ProjetoCapex> AdicionarProjetoAsync(ProjetoCapex projeto)
        {
            _context.ProjetosCapex.Add(projeto);
            await _context.SaveChangesAsync();
            return projeto;
        }

        public async Task<ProjetoCapex> AtualizarProjetoAsync(ProjetoCapex projeto)
        {
            _context.ProjetosCapex.Update(projeto);
            await _context.SaveChangesAsync();
            return projeto;
        }

        public async Task<ProjetoCapex> ObterProjetoPorIdAsync(int id)
        {
            return await _context.ProjetosCapex
                .Include(p => p.Embarcacao)
                .Include(p => p.JanelaOperacao)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<ProjetoCapex>> ObterProjetosAsync()
        {
            return await _context.ProjetosCapex
                .Include(p => p.Embarcacao)
                .Include(p => p.JanelaOperacao)
                .ToListAsync();
        }
    }
}