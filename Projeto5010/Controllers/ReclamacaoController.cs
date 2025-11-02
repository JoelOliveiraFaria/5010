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
    public class reclamacaoController : ControllerBase
    {
        private readonly Pro5010Context _context;

        public reclamacaoController(Pro5010Context context)
        {
            _context = context;
        }

        #region Create

        /// <summary>
        /// Cria uma nova reclamação
        /// </summary>
        /// <param name="newRec">Estrutura de dados da reclamação a ser criada</param>
        /// <returns>
        ///     Retorna BadRequest se os dados da reclamação estiverem ausentes
        ///     Retorna NotFound se o utilizador associado não existir na base de dados
        ///     Retorna Ok com o ID da reclamação criada
        /// </returns>
        [HttpPost("create")]
        public async Task<IActionResult> NewComplaint([FromBody] ReclamacaoCreateDTO newRec)
        {
            if (newRec == null)
                return BadRequest("Complaint data is missing.");

            var user = await _context.Utilizador
                .Where(u => u.UtilizadorId == newRec.UtilizadorId)
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound("User not found");

            DateOnly now = DateOnly.FromDateTime(DateTime.Now);

            var rec = new Reclamacao
            {
                Titulo = newRec.Titulo,
                Descricao = newRec.Descricao,
                Data = now,
                UtilizadorId = newRec.UtilizadorId
            };

            _context.Reclamacao.Add(rec);
            await _context.SaveChangesAsync();  // Inserir na db o Leilao e atualizar o Leilao ID com o valor atribuido pela propria db

            return Ok(rec.ReclamacaoId);
        }

        #endregion

        #region Página de Reclamações para user normal

        /// <summary>
        /// Lista todas as reclamações feitas por um utilizador
        /// </summary>
        /// <param name="userID">ID do utilizador que está a consultar as suas reclamações</param>
        /// <returns>
        ///     Retorna NotFound se não existir nenhuma reclamação associada ao utilizador
        ///     Retorna Ok com a lista de reclamações, incluindo o estado atual de cada uma
        /// </returns>
        [HttpGet("myReclamacoes")]
        public async Task<ActionResult<IEnumerable<ReclamacaoListDTO>>> GetMyComplaints([FromQuery] int userID)
        {

            var rec = await _context.Reclamacao
                .Where(r => r.UtilizadorId == userID)
                .Select(r => new ReclamacaoListDTO
                {
                    TicketsId = r.TicketsId,
                    Titulo = r.Titulo,
                    Descricao = r.Descricao,
                    Data = r.Data,
                    UtilizadorId = r.UtilizadorId,
                    ReclamacaoId = r.ReclamacaoId,
                    Estado = null
                })
                .ToListAsync();

            foreach (var r in rec)
            {
                var query = await _context.Tickets
                        .Where(t => t.TicketId == r.TicketsId)
                        .Select(t => t.Estado)
                        .FirstOrDefaultAsync();

                r.Estado = query == null ? "Em espera" : (query == "Concluido" ? "Caso Fechado" : "Em Progresso");
            }

            if (rec == null || !rec.Any())
            {
                return NotFound("No complaint found");
            }

            return Ok(rec);
        }

        /// <summary>
        /// Detalhes de uma reclamação
        /// </summary>
        /// <param name="recID">ID da reclamação a ser consultada</param>
        /// <param name="userID">ID do utilizador que está a tentar aceder aos detalhes</param>
        /// <returns>
        ///     Retorna NotFound se o utilizador não existir ou se a reclamação não pertencer ao utilizador nem estiver acessível por suporte  
        ///     Retorna Ok com as informações da reclamação e, se existir, os detalhes do ticket associado
        /// </returns>
        [HttpGet("Reclamacao={recID}")]
        public async Task<ActionResult<object>> MyComplaintsDetails(int recID, [FromQuery] int userID)
        {
            var user = await _context.Utilizador
                .FirstOrDefaultAsync(u => u.UtilizadorId == userID);

            if (user == null)
                return NotFound("User not found");

            var rec = await _context.Reclamacao
                .Where(r => (r.UtilizadorId == userID || user.IsSupport == true) && r.ReclamacaoId == recID) //Se user a tentar ver a reclamação é o criador da mesma ou suporte
                .FirstOrDefaultAsync();

            if (rec == null)
            {
                return NotFound("Complaint not found/from this user");
            }

            string? ticketDetails = null;

            if (rec.TicketsId != null)
            {
                ticketDetails = await _context.Tickets
                    .Where(t => t.TicketId == rec.TicketsId)
                    .Select(t => t.Detalhes)
                    .FirstOrDefaultAsync();
            }

            return Ok(new
            {
                complaint = new
                {
                    rec.Titulo,
                    rec.Descricao,
                    rec.Data,
                },
                ticketDetails
            });
        }
        #endregion

        #region Página de Reclamações para Suporte

        /// <summary>
        /// Lista todas as reclamações, com opção de filtrar apenas aquelas que ainda não possuem ticket associado
        /// </summary>
        /// <param name="search">Texto para filtrar por título da reclamação</param>
        /// <param name="all">Booleano que define se deve buscar todas as reclamações ou apenas as que não têm ticket</param>
        /// <returns>
        ///     Retorna NotFound se nenhuma reclamação for encontrada conforme os filtros aplicados  
        ///     Retorna Ok com a lista de reclamações correspondentes
        /// </returns>
        [HttpGet("[controller]-list")]
        public async Task<ActionResult<IEnumerable<ReclamacaoListDTO>>> GetComplaints([FromQuery] string? search, bool all)
        {
            var query = _context.Reclamacao.AsQueryable();

            if (!all)
            {
                query = query.Where(r => r.Tickets == null); // Only complaints with no tickets
            }

            if (!string.IsNullOrEmpty(search))
            {
                var normalizedSearch = search.Trim().ToLower();
                query = query.Where(l => l.Titulo.ToLower().Contains(normalizedSearch));
            }

            var reclamacoes = await query
                .Select(r => new ReclamacaoListDTO
                {
                    ReclamacaoId = r.ReclamacaoId,
                    Titulo = r.Titulo,
                    Descricao = r.Descricao,
                    Data = r.Data,
                    UtilizadorId = r.UtilizadorId,
                    TicketsId = r.TicketsId,
                })
                .ToListAsync();

            if (reclamacoes == null || !reclamacoes.Any())
            {
                return NotFound("No complaints without tickets associated found");
            }

            return Ok(reclamacoes);
        }

        /// <summary>
        /// Lista de tickets disponíveis para associação a uma reclamação específica (POP UP)
        /// </summary>
        /// <param name="recID">ID da reclamação que se pretende associar a um ticket</param>
        /// <param name="orderByImportance">Define se a lista deve ser ordenada por importância dos tickets</param>
        /// <returns>
        ///     Retorna NotFound se a reclamação ou o utilizador associado não forem encontrados  
        ///     Retorna NotFound se não existirem tickets disponíveis na mesma zona do utilizador  
        ///     Retorna Ok com a lista de tickets disponíveis para associação
        /// </returns>
        [HttpGet("AssociateToTicket={recID}")]
        public async Task<ActionResult<IEnumerable<TicketsListDTO>>> AssociateTicket(int recID, [FromQuery] bool orderByImportance)
        {
            var rec = await _context.Reclamacao
                .Include(r => r.Utilizador)
                .FirstOrDefaultAsync(r => r.ReclamacaoId == recID);

            if (rec == null || rec.Utilizador == null)
                return NotFound("Complaint or associated user not found");

            var query = _context.Tickets
                .Where(t => t.Estado != "Concluido" && t.Local == rec.Utilizador.CodigoPostal);

            if (orderByImportance)
            {
                query = query.OrderByDescending(t => t.Importancia);
            }

            var tickets = await query
                .Select(t => new TicketsListDTO
                {
                    TicketId = t.TicketId,
                    Titulo = t.Titulo,
                    Estado = t.Estado,
                    SupportName = t.Utilizador.Nome,
                })
                .ToListAsync();

            if (tickets == null || !tickets.Any())
            {
                return NotFound("No tickets found");
            }

            return Ok(tickets);
        }

        /// <summary>
        /// Lista todas as reclamações associadas a um determinado ticket
        /// </summary>
        /// <param name="TicketID">ID do ticket cujas reclamações associadas se pretende obter</param>
        /// <returns>
        ///     Retorna NotFound se nenhuma reclamação estiver associada ao ticket  
        ///     Retorna Ok com a lista de IDs das reclamações associadas
        /// </returns>
        [HttpGet("ticket={TicketID}")]
        public async Task<ActionResult> AllComplaintsAssociated(int TicketID)
        {
            var rec = await _context.Reclamacao
                .Where(r => r.TicketsId == TicketID)
                .Select(r => r.ReclamacaoId)
                .ToListAsync();

            if (rec == null)
                return NotFound("Complaint not found");

            return Ok(rec);
        }
        #endregion

        #region Associar reclamação a Ticket

        /// <summary>
        /// Associa uma reclamação a um ticket específico
        /// </summary>
        /// <param name="recID">ID da reclamação a ser associada</param>
        /// <param name="ticketID">ID do ticket ao qual a reclamação será associada</param>
        /// <returns>
        ///     Retorna NotFound se o ticket ou a reclamação não forem encontrados  
        ///     Retorna BadRequest se a reclamação já estiver associada a um ticket ou se não pertencer à mesma zona do ticket  
        ///     Retorna Ok com mensagem de sucesso após associação e atualização da importância do ticket
        /// </returns>
        [HttpPatch("[controller]={recID}_ticket={ticketID}")]
        public async Task<IActionResult> AssociateTicketToComplaint(int ticketID, int recID)
        {
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.TicketId == ticketID);

            if (ticket == null)
            {
                return NotFound("Ticket not found");
            }

            var rec = await _context.Reclamacao
                .Include(r => r.Utilizador)
                .FirstOrDefaultAsync(r => r.ReclamacaoId == recID);

            if (rec == null)
                return NotFound("No complaint found");

            if (ticket.Local != rec.Utilizador.CodigoPostal)
                return BadRequest("Ticket and complaint are from different places");

            if (rec.Tickets != null)
                return BadRequest("Complaint alreay has a ticket associated");

            rec.TicketsId = ticketID;

            ticket.Importancia += 1;

            await _context.SaveChangesAsync();

            return Ok("Ticket successfully associated to complaint.");
        }
        #endregion
    }
}
