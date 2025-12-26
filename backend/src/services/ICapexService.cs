using backend.src.models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.src.services
{
    public interface ICapexService
    {
        Task<ProjetoCapex> CriarProjetoAsync(ProjetoCapex projeto);
        Task<ProjetoCapex> AtualizarFaseProjetoAsync(int projetoId, models.EnumFaseProjeto novaFase, decimal? valorInvestimento = null);
        Task<ProjetoCapex> ObterProjetoAsync(int projetoId);
        Task<IEnumerable<ProjetoCapex>> ListarProjetosAsync();
    }
}
