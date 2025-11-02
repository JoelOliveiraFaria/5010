using Xunit;
using Projeto5010.Controllers;
using Projeto5010.Context;
using Projeto5010.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace Projeto5010.Tests
{
    public class ReclamacaoControllerTests
    {
        private readonly Pro5010Context _context;
        private readonly reclamacaoController _controller;

        public ReclamacaoControllerTests()
        {
            var options = new DbContextOptionsBuilder<Pro5010Context>()
                .UseInMemoryDatabase("ReclamacaoTestDb")
                .Options;

            _context = new Pro5010Context(options);
            _context.Database.EnsureCreated();
            _controller = new reclamacaoController(_context);
        }

        [Fact]
        public async Task NewComplaint_ReturnsBadRequest_IfDataMissing()
        {
            var result = await _controller.NewComplaint(null);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task NewComplaint_ReturnsOk_IfValid()
        {
            var user = new Utilizador
            {
                UtilizadorId = 1,
                CodigoPostal = "1234-123",
                Nome = "Test User",
                Email = "test@example.com",
                Password = "password123",
                Contato = "123456789",
                Morada = "Test Address"
            };
            _context.Utilizador.Add(user);
            await _context.SaveChangesAsync();

            var dto = new ReclamacaoCreateDTO
            {
                Titulo = "Test",
                Descricao = "Desc",
                UtilizadorId = 1
            };

            var result = await _controller.NewComplaint(dto);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<int>(ok.Value);
        }

        [Fact]
        public async Task GetMyComplaints_ReturnsNotFound_IfNone()
        {
            var result = await _controller.GetMyComplaints(99);
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetMyComplaints_ReturnsComplaints_IfFound()
        {
            _context.Reclamacao.Add(new Reclamacao
            {
                Titulo = "Test",
                Descricao = "Test Description", // Add this required field
                UtilizadorId = 2,
                Data = DateOnly.FromDateTime(System.DateTime.Now)
            });
            await _context.SaveChangesAsync();

            var result = await _controller.GetMyComplaints(2);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.IsAssignableFrom<IEnumerable<ReclamacaoListDTO>>(ok.Value);
        }

        [Fact]
        public async Task MyComplaintsDetails_ReturnsBadRequest_IfUnauthorized()
        {
            _context.Utilizador.Add(new Utilizador
            {
                UtilizadorId = 3,
                IsSupport = false,
                CodigoPostal = "1234-123", // Add required fields
                Nome = "Test User",
                Email = "test@example.com",
                Password = "password123",
                Contato = "123456789",
                Morada = "Test Address"
            });
            await _context.SaveChangesAsync();

            var result = await _controller.MyComplaintsDetails(1, 3);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task AssociateTicketToComplaint_ReturnsBadRequest_IfDifferentLocation()
        {
            var user = new Utilizador
            {
                UtilizadorId = 10,
                CodigoPostal = "9999-999",
                Nome = "Test User",
                Email = "test@example.com",
                Password = "password123",
                Contato = "123456789",
                Morada = "Test Address"
            };
            var ticket = new Tickets
            {
                TicketId = 10,
                Local = "1111-111",
                Titulo = "Test Ticket",
                Estado = "Pendente" // Adicionando a propriedade "Estado"
            };
            var rec = new Reclamacao
            {
                ReclamacaoId = 10,
                Utilizador = user,
                Titulo = "Test Reclamacao",
                Descricao = "Test Description"
            };

            _context.Utilizador.Add(user);
            _context.Tickets.Add(ticket);
            _context.Reclamacao.Add(rec);
            await _context.SaveChangesAsync();

            var result = await _controller.AssociateTicketToComplaint(10, 10);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task AssociateTicketToComplaint_ReturnsOk_IfSuccess()
        {
            var user = new Utilizador
            {
                UtilizadorId = 20,
                CodigoPostal = "5555-555",
                Nome = "Test User",
                Email = "test@example.com",
                Password = "password123",
                Contato = "123456789",
                Morada = "Test Address"
            };
            var ticket = new Tickets
            {
                TicketId = 20,
                Local = "5555-555",
                Importancia = 1,
                Titulo = "Test Ticket",
                Estado = "Pendente" // Adicionando a propriedade "Estado"
            };
            var rec = new Reclamacao
            {
                ReclamacaoId = 20,
                Utilizador = user,
                Titulo = "Test Reclamacao",
                Descricao = "Test Description"
            };

            _context.Utilizador.Add(user);
            _context.Tickets.Add(ticket);
            _context.Reclamacao.Add(rec);
            await _context.SaveChangesAsync();

            var result = await _controller.AssociateTicketToComplaint(20, 20);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Contains("successfully", ok.Value.ToString());
        }
    }
}
