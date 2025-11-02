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
    public class ticketsController : ControllerBase
    {
        private readonly Pro5010Context _context;

        public ticketsController(Pro5010Context context)
        {
            _context = context;
        }

        #region Create

        /// <summary>
        /// Cria um novo ticket com base numa reclamação existente
        /// </summary>
        /// <param name="reclamao_id">ID da reclamação para a qual o ticket será criado</param>
        /// <param name="newTicket">Estrutura com os dados do novo ticket</param>
        /// <returns>
        ///     Retorna NotFound se a reclamação não for encontrada  
        ///     Retorna BadRequest se a reclamação já estiver associada a um ticket, se faltar o título ou se o código postal for inválido  
        ///     Retorna Ok com o ID do ticket criado após associação à reclamação
        /// </returns>
        [HttpPost("newTicket/rec={reclamao_id}")]
        public async Task<IActionResult> NewTicket(int reclamao_id, [FromBody] TicketsCreateDTO newTicket)
        {
            var rec = await _context.Reclamacao
                .Include(r => r.Utilizador)
                .FirstOrDefaultAsync(r => r.ReclamacaoId == reclamao_id);

            if (rec == null)
            {
                return NotFound();
            }
            if (rec.TicketsId != null)
                return BadRequest("Complaint already has a ticket");

            if (string.IsNullOrEmpty(newTicket.Titulo))
                return BadRequest("No title");

            bool postalExists = await _context.CodigoPostal
                .AnyAsync(c => c.CodigoPostal1 == rec.Utilizador.CodigoPostal);

            if (!postalExists)
                return BadRequest("Codigo Postal inválido");

            var ticket = new Tickets
            {
                Titulo = newTicket.Titulo,
                Descricao = newTicket.Descricao,
                Detalhes = newTicket.Detalhes,
                Estado = "Em espera",
                Local = rec.Utilizador.CodigoPostal,
                SuporteId = newTicket.SupportId,
                Importancia = 1,
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            rec.TicketsId = ticket.TicketId;

            _context.Reclamacao.Update(rec);
            await _context.SaveChangesAsync();

            return Ok(ticket.TicketId);
        }
        #endregion

        #region Lista de Tickets

        /// <summary>
        /// Retorna todos os tickets que ainda não foram concluídos
        /// </summary>
        /// <param name="search">Texto para filtrar os títulos dos tickets</param>
        /// <param name="orderByImportance">Se verdadeiro, ordena os tickets por importância decrescente</param>
        /// <returns>
        ///     Retorna uma lista de tickets não concluídos  
        ///     Retorna NotFound se nenhum ticket for encontrado
        /// </returns>
        [HttpGet("ticketList")]
        public async Task<ActionResult<IEnumerable<TicketsListDTO>>> GetAllTickets([FromQuery] string? search, [FromQuery] bool orderByImportance)
        {
            var query = _context.Tickets
                .Where(t => t.Estado != "Concluido")
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                var normalizedSearch = search.Trim().ToLower();
                query = query.Where(t => t.Titulo.ToLower().Contains(normalizedSearch));
            }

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
        /// Retorna todos os tickets atribuídos a um determinado suporte que ainda não foram concluídos
        /// </summary>
        /// <param name="supportID">ID do utilizador de suporte</param>
        /// <param name="search">Texto para filtrar os títulos dos tickets</param>
        /// <param name="orderByImportance">Se verdadeiro, ordena os tickets por importância decrescente</param>
        /// <returns>
        ///     Lista de tickets atribuídos ao suporte especificado  
        ///     Retorna NotFound se nenhum ticket for encontrado
        /// </returns>
        [HttpGet("MyTickets")]
        public async Task<ActionResult<IEnumerable<TicketsListDTO>>> GetMyTickets([FromQuery] int supportID, [FromQuery] string? search, [FromQuery] bool orderByImportance)
        {
            var query = _context.Tickets
                .Where(t => t.Estado != "Concluido" && t.SuporteId == supportID)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                var normalizedSearch = search.Trim().ToLower();
                query = query.Where(t => t.Titulo.ToLower().Contains(normalizedSearch));
            }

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
        #endregion

        #region Dentro de um Ticket

        /// <summary>
        /// Retorna os detalhes completos de um ticket específico, desde que o usuário seja um membro de suporte.
        /// </summary>
        /// <param name="ticketID">ID do ticket a ser consultado</param>
        /// <param name="userID">ID do usuário que solicita os detalhes do ticket</param>
        /// <returns>
        ///     Detalhes do ticket (Título, Estado, Descrição, etc.) 
        ///     Retorna NotFound se o ticket ou o usuário não forem encontrados, ou BadRequest se o usuário não for do suporte
        /// </returns>
        [HttpGet("ticket={ticketID}")]
        public async Task<ActionResult<TicketsDetailsDTO>> GetTicketDetails(int ticketID, [FromQuery] int userID)
        {
            var user = await _context.Utilizador
                .Where(u => u.UtilizadorId == userID)
                .Select(u => new { u.IsSupport, u.Nome })
                .FirstOrDefaultAsync();
            if (user == null)
                return NotFound("User not found");
            if (!user.IsSupport)
                return BadRequest("User is not a support member");

            var fullticket = await _context.Tickets
                .Where(t => t.TicketId == ticketID)
                .FirstOrDefaultAsync();

            if (fullticket == null)
                return NotFound("Ticket not found");

            var ticket = new TicketsDetailsDTO
            {
                TicketId = fullticket.TicketId,
                Estado = fullticket.Estado,
                Titulo = fullticket.Titulo,
                Descricao = fullticket.Descricao,
                Detalhes = fullticket.Detalhes,
                Local = fullticket.Local,
                Importancia = fullticket.Importancia
            };
            return Ok(ticket);
        }

        /// <summary>
        /// Altera o estado de um ticket, validando a transição permitida entre os estados.
        /// </summary>
        /// <param name="ticketID">ID do ticket a ter o estado alterado</param>
        /// <param name="currentState">Estado atual do ticket</param>
        /// <param name="newState">Novo estado para o ticket</param>
        /// <returns>
        ///     Retorna Ok com a mensagem de sucesso, ou BadRequest se a transição não for permitida ou o estado atual for diferente do informado
        ///     Retorna NotFound se o ticket não for encontrado
        /// </returns>
        [HttpPatch("changeState={ticketID}")]
        public async Task<ActionResult> ChangeTicketState(int ticketID, [FromQuery] string currentState, [FromQuery] string newState)
        {
            var validTransitions = new Dictionary<string, List<string>>
            {
                { "Em espera", new List<string> { "Em progresso" } },
                { "Em progresso", new List<string> { "Em espera", "Para aprovação" } },
                { "Para aprovação", new List<string> { "Em espera", "Concluido" } }
            };

            var ticket = await _context.Tickets.FindAsync(ticketID);
            if (ticket == null)
                return NotFound("Ticket not found");

            if (ticket.Estado != currentState)
                return BadRequest("Current state does not match the ticket's state");

            if (!validTransitions.ContainsKey(currentState) || !validTransitions[currentState].Contains(newState))
                return BadRequest($"Cannot transition from '{currentState}' to '{newState}'");

            ticket.Estado = newState;
            await _context.SaveChangesAsync();

            return Ok($"Ticket {ticketID} state changed to '{newState}'");
        }

        /// <summary>
        /// Atualiza os dados de um ticket existente, como título, descrição e detalhes.
        /// </summary>
        /// <param name="updatedTicket">Objeto com os novos dados do ticket</param>
        /// <returns>
        ///     Retorna Ok com a mensagem de sucesso, ou NotFound se o ticket não for encontrado
        ///     Retorna BadRequest se os dados do ticket estiverem ausentes
        /// </returns>
        [HttpPut("UpdateTicket")]
        public async Task<ActionResult> UpdateTicket([FromBody] TicketsUpdateDTO updatedTicket)
        {
            if (updatedTicket == null)
                return BadRequest("Missing ticket info");

            var ticket = await _context.Tickets.FindAsync(updatedTicket.TicketId);
            if (ticket == null)
                return NotFound($"Ticket with ID {updatedTicket.TicketId} not found");

            ticket.Titulo = updatedTicket.Titulo;
            ticket.Descricao = updatedTicket.Descricao;
            ticket.Detalhes = updatedTicket.Detalhes;

            await _context.SaveChangesAsync();

            return Ok($"Ticket {ticket.TicketId} has been updated");
        }
        #endregion
    }
}
