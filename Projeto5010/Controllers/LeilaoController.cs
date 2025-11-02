using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto5010.Context;
using Projeto5010.Models;

namespace Projeto5010.Controllers
{
    [Route("[Controller]")]
    [ApiController]
    public class leiloesController : ControllerBase
    {
        private readonly Pro5010Context _context;

        public leiloesController(Pro5010Context context)
        {
            _context = context;
        }

        /// <summary>
        /// Criar novo Leilão
        /// </summary>
        /// <param name="newLeilao"> Estrutura de dados de um leilão </param>
        /// <returns>
        ///     Retorna 3 tipoes de BadRequest:
        ///     -Algum campo não está a ser recebido "Data is missing"
        ///     -Valores para a duração e do preço inicial não são válidos
        ///     -Data de inicio para o leilão inválida, data já passou
        ///     Retorna NotFound se o ID do vendedor dentro da estrutura não corresponder a nenhum utilizador na base de dados
        ///     Retorna Ok com o ID de Leilão
        /// </returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreateLeilaoWithImages([FromBody] LeilaoFullDTO newLeilao)
        {
            if (newLeilao == null)
                return BadRequest("Data is missing.");


            var user = await _context.Utilizador
                .Where(u => u.UtilizadorId == newLeilao.UtilizadorId)
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound("User not found");

            if (newLeilao.Valor <= 0 || newLeilao.Duracao <= 0)
                return BadRequest("Valor inicial e duração devem ser positivos.");

            DateOnly now = DateOnly.FromDateTime(DateTime.Now);
            if (now > newLeilao.DataInicio)
                return BadRequest("Data inválida");

            var estado = now == newLeilao.DataInicio ? "Ativo" : "Por começar";

            var leilao = new Leilao
            {
                Titulo = newLeilao.Titulo,
                Descricao = newLeilao.Descricao,
                Valor = newLeilao.Valor,
                Estado = estado,
                DataInicio = newLeilao.DataInicio,
                Duracao = newLeilao.Duracao,
                UtilizadorId = newLeilao.UtilizadorId
            };

            _context.Leilao.Add(leilao);
            await _context.SaveChangesAsync();  // Inserir na db o Leilao e atualizar o Leilao ID com o valor atribuido pela propria db

            return Ok(leilao.LeilaoId);
        }

        /// <summary>
        /// Lista de todos os leilões da mesma zona que o utilizador
        /// </summary>
        /// <param name="userID"> ID do utilizador que está a pesquisar </param>
        /// <param name="search"> Filtro de pesquisa </param>
        /// <returns>
        ///     Retorna NotFound se o código postal do utilizador não for encontrado na base de dados
        ///     Retorna NotFound se nenhum leilão for encontrada no mesmo código postal que o utilizador
        /// </returns>
        [HttpGet("local-leiloes")]
        public async Task<ActionResult<IEnumerable<LeilaoDTO>>> GetLocalAuctions([FromQuery] int userID, [FromQuery] string? search)
        {
            string? codigoPostal = await _context.Utilizador
                .Where(u => u.UtilizadorId == userID)
                .Select(u => u.CodigoPostal)
                .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(codigoPostal))
            {
                return NotFound("Couldn't find user's Postal Code");
            }

            var query = _context.Leilao
                .Where(l => l.Utilizador.CodigoPostal == codigoPostal);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var normalizedSearch = search.Trim().ToLower();
                query = query.Where(l => l.Titulo.ToLower().Contains(normalizedSearch));
            }

            var leiloes = await query
                .Where(l => l.Estado != "Fechado")
                .Select(l => new LeilaoDTO
                {
                    LeilaoID = l.LeilaoId,
                    Titulo = l.Titulo,
                    ValorInicial = l.Valor,
                    ValorAtual = l.MaiorLance ?? l.Valor,
                    DataInicio = l.DataInicio,
                    Duracao = l.Duracao,
                    Estado = l.Estado,
                    LeilaoImagem = l.LeilaoImagem
                })
                .ToListAsync();

            if (leiloes == null || !leiloes.Any())
            {
                return NotFound("No auctions found");
            }

            return Ok(leiloes);
        }

        /// <summary>
        /// Lista de todos os meus leilão
        /// </summary>
        /// <param name="userID"> ID do utilizador</param>
        /// <returns>
        ///     Retorna NotFound se nenhum leilão for encontrado
        ///     Retorna Ok com a lista de todos os leilões do utilizador
        /// </returns>
        [HttpGet("myLeiloes")]
        public async Task<ActionResult<IEnumerable<LeilaoDTO>>> GetMyAuctions([FromQuery] int userID)
        {
           
            var leiloes = await _context.Leilao
                .Where(l => l.UtilizadorId == userID)
                .Select(l => new LeilaoDTO
                {
                    Titulo = l.Titulo,
                    LeilaoID = l.LeilaoId,
                    ValorInicial = l.Valor,
                    ValorAtual = l.MaiorLance ?? l.Valor,
                    Estado = l.Estado,
                    DataInicio = l.DataInicio,
                    Duracao = l.Duracao,
                    LeilaoImagem = l.LeilaoImagem
                })
                .ToListAsync();

            if (leiloes == null || !leiloes.Any())
            {
                return NotFound("No auctions found");
            }

            return Ok(leiloes);
        }

        /// <summary>
        /// Detalhes de um leilão
        /// </summary>
        /// <param name="id"> ID do leilão a ser acedido </param>
        /// <param name="userID"> ID do utilizador a tentar abrir o leilão</param>
        /// <returns>
        ///     Retorna NotFound se não encontrar o leilão com o id recebido
        ///     Retorna BadRequest se o utilizador que abriu o leilão não tiver o mesmo código postal que o vendedor (não é da mesma zona)
        ///     Retorna Todas as informações relevantes sobre o leilão
        /// </returns>
        [HttpGet("item={id}")]
        public async Task<ActionResult<LeilaoFullDTO>> GetItemAuctions(int id, [FromQuery] int userID)
        {
            // Step 1: Get buyer's postal code
            string? buyerPostalCode = await _context.Utilizador
                .Where(u => u.UtilizadorId == userID)
                .Select(u => u.CodigoPostal)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(buyerPostalCode))
                return NotFound("Couldn't find user's Postal Code");

            // Step 2: Get seller ID from auction
            var leilao = await _context.Leilao
                .Where(l => l.LeilaoId == id)
                .Select(l => new LeilaoFullDTO
                {
                    LeilaoId = l.LeilaoId,
                    Titulo = l.Titulo,
                    Descricao = l.Descricao,
                    Valor = l.Valor,
                    MaiorLance = l.MaiorLance,
                    DataInicio = l.DataInicio,
                    Estado = l.Estado,
                    Duracao = l.Duracao,
                    UtilizadorId = l.UtilizadorId
                })
                .FirstOrDefaultAsync();

            if (leilao == null)
                return NotFound("Auction not found");

            // Step 3: Get seller's postal code
            string? sellerPostalCode = await _context.Utilizador
                .Where(u => u.UtilizadorId == leilao.UtilizadorId)
                .Select(u => u.CodigoPostal)
                .FirstOrDefaultAsync();

            if (sellerPostalCode != buyerPostalCode)
                return BadRequest("User is not from the same postal code");

            return Ok(leilao);
        }

        /// <summary>
        /// Terminar leilão
        /// </summary>
        /// <param name="id"> ID do leilão</param>
        /// <returns>
        ///     Retorna NotFound se não encontrar nenhum leilão com o ID
        ///     Retorna Ok com mensagem de sucesso na operação
        /// </returns>
        [HttpPatch("endLeilao={id}")]
        public async Task<IActionResult> EndAuction(int id)
        {
            var leilao = await _context.Leilao.FindAsync(id);
            if (leilao == null)
            {
                return NotFound("Auction not found");
            }

            leilao.Estado = "Fechado";
            await _context.SaveChangesAsync();

            return Ok("Auction ended successfully");
        }
    }
}
