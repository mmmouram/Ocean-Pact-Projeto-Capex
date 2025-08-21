using backend.src.models;
using backend.src.repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.src.services
{
    public class CapexService : ICapexService
    {
        private readonly ICapexRepository _capexRepository;
        public CapexService(ICapexRepository capexRepository)
        {
            _capexRepository = capexRepository;
        }
        
        public async Task<ProjetoCapex> CriarProjetoAsync(ProjetoCapex projeto)
        {
            // Status inicial de 'Estimado' já é definido no modelo
            return await _capexRepository.AdicionarProjetoAsync(projeto);
        }

        public async Task<ProjetoCapex> AtualizarFaseProjetoAsync(int projetoId, EnumFaseProjeto novaFase, decimal? valorInvestimento = null)
        {
            var projeto = await _capexRepository.ObterProjetoPorIdAsync(projetoId);
            if (projeto == null)
                throw new Exception("Projeto não encontrado");

            // Atualiza a fase do projeto
            projeto.FaseProjeto = novaFase;
            if (valorInvestimento.HasValue)
            {
                projeto.ValorInvestimento = valorInvestimento.Value;
                if (novaFase == EnumFaseProjeto.Empenhado)
                {
                    projeto.DataAprovacao = DateTime.UtcNow;
                }
            }

            // Aqui pode ser adicionada a integração com TM Master, SGO ou Protheus conforme necessário

            return await _capexRepository.AtualizarProjetoAsync(projeto);
        }

        public async Task<ProjetoCapex> ObterProjetoAsync(int projetoId)
        {
            return await _capexRepository.ObterProjetoPorIdAsync(projetoId);
        }

        public async Task<IEnumerable<ProjetoCapex>> ListarProjetosAsync()
        {
            return await _capexRepository.ObterProjetosAsync();
        }
    }
}