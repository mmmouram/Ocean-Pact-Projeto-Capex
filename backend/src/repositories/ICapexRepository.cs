using backend.src.models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.src.repositories
{
    public interface ICapexRepository
    {
        Task<ProjetoCapex> AdicionarProjetoAsync(ProjetoCapex projeto);
        Task<ProjetoCapex> AtualizarProjetoAsync(ProjetoCapex projeto);
        Task<ProjetoCapex> ObterProjetoPorIdAsync(int id);
        Task<IEnumerable<ProjetoCapex>> ObterProjetosAsync();
    }
}