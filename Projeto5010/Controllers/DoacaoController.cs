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
    [Route("[controller]")]
    [ApiController]
    public class doacaoController : ControllerBase
    {
        private readonly Pro5010Context _context;

        public doacaoController(Pro5010Context context)
        {
            _context = context;
        }

        /// <summary>
        /// Nova doação
        /// </summary>
        /// <param name="newDono"> Estrutura de dados com informações sobre a nova doação</param>
        /// <returns>
        ///     Retorna BadRequest se faltar informação dentro da estrutura
        ///     Retorna Ok com ID de doação se operação foi efetuada com sucesso
        /// </returns>
        [HttpPost("")]
        public async Task<IActionResult> NewDonation([FromBody] DoacaoDTO newDono)
        {
            if (newDono == null)
                return BadRequest("Donation data is missing.");

            var donation = new Doacao
            {
                Valor = newDono.Valor,
                UtilizadorId = newDono.UtilizadorId,
                AngariacaoId = newDono.AngariacaoId
            };

            var angariacao = await _context.Angariacao.FindAsync(newDono.AngariacaoId);
            if (angariacao != null)
            {
                angariacao.ValorAtual += newDono.Valor;
                await _context.SaveChangesAsync(); // save updated total
            }

            _context.Doacao.Add(donation);
            await _context.SaveChangesAsync();  // Inserir na db o Leilao e atualizar o Leilao ID com o valor atribuido pela propria db

            return Ok(donation.DoacaoId);
        }
    }
}
