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
    public class angariacaoController : ControllerBase
    {
        private readonly Pro5010Context _context;

        public angariacaoController(Pro5010Context context)
        {
            _context = context;
        }

        /// <summary>
        /// Criar nova angariação
        /// </summary>
        /// <param name="newAng"> Estrutura de dados parcial da classe Angariação (AngariacaoCreateDTO)</param>
        /// <returns>
        ///     Retorna 3 tipoes de BadRequest:
        ///     -Algum campo não está a ser recebido "Data is missing"
        ///     -Valores para a duração e da meta não são válidos
        ///     -Data de inicio para a angariação inválida, data já passou
        ///     Se concluir com sucesso envia o ID da nova angariação criada
        /// </returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreateAngariacaoWithImages([FromBody] AngariacaoCreateDTO newAng)
        {
            if (newAng == null)
                return BadRequest("Data is missing.");

            if (newAng.ValorMeta <= 0 || newAng.Duracao <= 0)
                return BadRequest("Valor inicial e duração devem ser positivos.");

            DateOnly now = DateOnly.FromDateTime(DateTime.Now);
            if (now > newAng.DataInicio)
                return BadRequest("Data inválida");

            var estado = now == newAng.DataInicio ? "Ativo" : "Por começar";

            var ang = new Angariacao
            {
                Titulo = newAng.Titulo,
                Descricao = newAng.Descricao,
                ValorMeta = newAng.ValorMeta,
                Estado = estado,
                DataInicio = newAng.DataInicio,
                Duracao = newAng.Duracao,
                UtilizadorId = newAng.UtilizadorId
            };

            _context.Angariacao.Add(ang);
            await _context.SaveChangesAsync();  // Inserir na db o Leilao e atualizar o Leilao ID com o valor atribuido pela propria db

            return Ok(ang.AngariacaoId);
        }

        /// <summary>
        /// Lista de todas as angariações da mesma zona que o utilizador
        /// </summary>
        /// <param name="userID"> ID do utilizador que está a pesquisar </param>
        /// <param name="search"> Filtro de pesquisa </param>
        /// <returns>
        ///     Retorna NotFound se o código postal do utilizador não for encontrado na base de dados
        ///     Retorna NotFound se nenhuma angariação for encontrada no mesmo código postal que o utilizador
        /// </returns>
        [HttpGet("local-ang")]
        public async Task<ActionResult<IEnumerable<Angariacao>>> GetLocalAngariacao([FromQuery] int userID, [FromQuery] string? search)
        {

            var user = await _context.Utilizador
                .FirstOrDefaultAsync(u => u.UtilizadorId == userID);

            if (user == null)
            {
                return NotFound("Couldn't find user's Postal Code");
            }

            var query = _context.Angariacao
                .Where(a => a.Utilizador.CodigoPostal == user.CodigoPostal);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var normalizedSearch = search.Trim().ToLower();
                query = query.Where(l => l.Titulo.ToLower().Contains(normalizedSearch));
            }

            var ang = await query
                .Where(a => a.Estado != "Fechado")
                .Select(a => new AngariacaoDTO
                {
                    AngariacaoId = a.AngariacaoId,
                    Titulo = a.Titulo,
                    ValorAtual = a.ValorAtual,
                    ValorMeta = a.ValorMeta,
                    Estado = a.Estado,
                    DataInicio = a.DataInicio,
                    Duracao = a.Duracao
                })
                .ToListAsync();

            if (ang == null || !ang.Any())
            {
                return NotFound("No auctions found");
            }

            return Ok(ang);
        }

        /// <summary>
        /// Detalhes de uma angariação
        /// </summary>
        /// <param name="id"> ID da Angariação a ser acedida </param>
        /// <param name="userID"> ID do utilizador a tentar abrir a angariação </param>
        /// <returns>
        ///     Retorna NotFound se não encontrar a angariação com o id recebido
        ///     Retorna BadRequest se o utilizador que abriu a angariação não tiver o mesmo código postal que o criador da angariação (não é da mesma zona)
        ///     Retorna Todas as informações relevantes sobre a angariação e doações
        /// </returns>
        [HttpGet("ang={id}")]
        public async Task<ActionResult> GetAngariacao(int id, [FromQuery] int userID)
        {
            string? codigoPostal = await _context.Utilizador
                .Where(u => u.UtilizadorId == userID)
                .Select(u => u.CodigoPostal)
                .FirstOrDefaultAsync();

            var angariacao = await _context.Angariacao
                .Include(a => a.Utilizador)
                .FirstOrDefaultAsync(a => a.AngariacaoId == id);


            if (angariacao == null)
            {
                return NotFound();
            }

            if (angariacao.Utilizador.CodigoPostal != codigoPostal)
                return BadRequest("User is not from the same Postal Code");

            var maiordono = await _context.Doacao
                .Where(d => d.AngariacaoId == id)
                .OrderByDescending(d => d.Valor)
                .Select(d => new { d.Utilizador.Nome, d.Valor })
                .FirstOrDefaultAsync();

            var recentdono = await _context.Doacao
                .Where(d => d.AngariacaoId == id)
                .OrderByDescending(d => d.DoacaoId)
                .Select(d => new { d.Utilizador.Nome, d.Valor })
                .FirstOrDefaultAsync();

            var primeiradono = await _context.Doacao
                .Where(d => d.AngariacaoId == id)
                .OrderBy(d => d.DoacaoId)
                .Select(d => new { d.Utilizador.Nome, d.Valor })
                .FirstOrDefaultAsync();

            var qty = await _context.Doacao
                .Where(d => d.AngariacaoId == id)
                .CountAsync();

            return Ok(new
            {
                angariacao = new
                {
                    angariacao.AngariacaoId,
                    angariacao.Titulo,
                    angariacao.Descricao,
                    angariacao.ValorAtual,
                    angariacao.ValorMeta,
                    angariacao.DataInicio,
                    angariacao.Duracao,
                    qtyDoacoes = qty,
                },
                maiorDono = maiordono,
                donoRecente = recentdono,
                primeiroDono = primeiradono
            });
        }

        /// <summary>
        /// Lista de todas as minhas angariações
        /// </summary>
        /// <param name="userID"> ID do utilizador</param>
        /// <returns>
        ///     Retorna NotFound se nenhuma angariação for encontrada
        ///     Retorna Ok com a lista de todas as angariações do utilizador
        /// </returns>
        [HttpGet("myAng")]
        public async Task<ActionResult<IEnumerable<AngariacaoDTO>>> GetMyAng([FromQuery] int userID)
        {

            var ang = await _context.Angariacao
                .Where(a => a.UtilizadorId == userID)
                .Select(a => new AngariacaoDTO
                {
                    AngariacaoId = a.AngariacaoId,
                    Titulo = a.Titulo,
                    ValorMeta = a.ValorMeta,
                    ValorAtual = a.ValorAtual,
                    Estado = a.Estado,
                    DataInicio = a.DataInicio,
                    Duracao = a.Duracao
                })
                .ToListAsync();

            if (ang == null || !ang.Any())
            {
                return NotFound("No fundraise found");
            }

            return Ok(ang);
        }

        /// <summary>
        /// Terminar angariação
        /// </summary>
        /// <param name="id"> ID da anagariação</param>
        /// <returns>
        ///     Retorna NotFound se não encontrar nenhuma angariação com o id
        ///     Retorna Ok com mensagem de sucesso na operação
        /// </returns>
        [HttpPatch("endAng={id}")]
        public async Task<IActionResult> EndAng(int id)
        {
            var ang = await _context.Angariacao.FindAsync(id);
            if (ang == null)
            {
                return NotFound("Fundraise not found");
            }

            ang.Estado = "Fechado";
            await _context.SaveChangesAsync();

            return Ok("Fundraise ended successfully");
        }
    }
}
