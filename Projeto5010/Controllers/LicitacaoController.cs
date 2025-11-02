using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto5010.Context;
using Projeto5010.Models;

namespace Projeto5010.Controllers
{
    [Route("")]
    [ApiController]
    public class licitacaoController : ControllerBase
    {
        private readonly Pro5010Context _context;

        public licitacaoController(Pro5010Context context)
        {
            _context = context;
        }

        /// <summary>
        /// Nova licitação
        /// </summary>
        /// <param name="NewLicitacao"> Estrutura de dados com informações sobre a nova licitação</param>
        /// <returns>
        ///     Retorna BadRequest se faltar informação dentro da estrutura
        ///     Retorna Ok com ID do leilão se operação foi efetuada com sucesso
        /// </returns>
        [HttpPost("[controller]")]
        public async Task<IActionResult> NewLicitacao([FromBody] LicitacaoDTO NewLicitacao)
        {
            if (NewLicitacao == null)
                return BadRequest("Data is missing.");

            var licitacao = new Licitacao
            {
                Valor = NewLicitacao.Valor,
                UtilizadorId = NewLicitacao.UtilizadorId,
                LeilaoId = NewLicitacao.LeilaoId
            };

            var leilao = await _context.Leilao.FindAsync(NewLicitacao.LeilaoId);
            if (leilao != null)
            {
                leilao.MaiorLance = NewLicitacao.Valor;
                await _context.SaveChangesAsync(); // save updated total
            }

            _context.Licitacao.Add(licitacao);
            await _context.SaveChangesAsync();  // Inserir na db o Leilao e atualizar o Leilao ID com o valor atribuido pela propria db

            return Ok(licitacao.LeilaoId);
        }

        /// <summary>
        /// Lista de licitações
        /// </summary>
        /// <param name="leilaoID"> ID do leilão</param>
        /// <returns>
        ///     Retorna NotFound se não existirem licitações para o leilão ID recebido
        ///     Retorna Ok com lista de licitações do leilão
        /// </returns>
        [HttpGet("[controller]/leilaoID={leilaoID}")]
        public async Task<IActionResult> LeilaoHistory(int leilaoID)
        {
            var lic = await _context.Licitacao
                .Where(l => l.LeilaoId == leilaoID)
                .Select(l => new
                {
                    Utilizador = l.Utilizador.Nome,
                    l.Valor,
                })
                .ToListAsync();

            if (!lic.Any())
                return NotFound("No bids found for this auction.");

            return Ok(lic);
        }
    }
}
