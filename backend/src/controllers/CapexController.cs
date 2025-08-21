using backend.src.models;
using backend.src.services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace backend.src.controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CapexController : ControllerBase
    {
        private readonly ICapexService _capexService;

        public CapexController(ICapexService capexService)
        {
            _capexService = capexService;
        }
        
        // Endpoint para cadastro de novo projeto de CAPEX
        [HttpPost]
        [Route("criar")]
        public async Task<IActionResult> CriarProjeto([FromBody] ProjetoCapex projeto)
        {
            try
            {
                var novoProjeto = await _capexService.CriarProjetoAsync(projeto);
                return Ok(novoProjeto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Endpoint para atualizar as fases do projeto
        [HttpPut]
        [Route("atualizar-fase/{projetoId}")]
        public async Task<IActionResult> AtualizarFase(int projetoId, [FromQuery] EnumFaseProjeto novaFase, [FromQuery] decimal? valorInvestimento)
        {
            try
            {
                var projetoAtualizado = await _capexService.AtualizarFaseProjetoAsync(projetoId, novaFase, valorInvestimento);
                return Ok(projetoAtualizado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Endpoint para obter um projeto específico
        [HttpGet]
        [Route("{projetoId}")]
        public async Task<IActionResult> ObterProjeto(int projetoId)
        {
            var projeto = await _capexService.ObterProjetoAsync(projetoId);
            if (projeto == null)
            {
                return NotFound("Projeto não encontrado");
            }
            return Ok(projeto);
        }

        // Endpoint para listar todos os projetos
        [HttpGet]
        [Route("listar")]
        public async Task<IActionResult> ListarProjetos()
        {
            var projetos = await _capexService.ListarProjetosAsync();
            return Ok(projetos);
        }
    }
}