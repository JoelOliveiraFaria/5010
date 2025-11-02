using Xunit;
using Projeto5010.Controllers;
using Projeto5010.Context;
using Projeto5010.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace Projeto5010.Tests
{
    public class LicitacaoControllerTests
    {
        private readonly Pro5010Context _context;
        private readonly licitacaoController _controller;

        public LicitacaoControllerTests()
        {
            var options = new DbContextOptionsBuilder<Pro5010Context>()
                .UseInMemoryDatabase("LicitacaoTestDb")
                .Options;

            _context = new Pro5010Context(options);
            _context.Database.EnsureCreated();
            _controller = new licitacaoController(_context);
        }

        [Fact]
        public async Task NewLicitacao_ReturnsBadRequest_IfNull()
        {
            var result = await _controller.NewLicitacao(null);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task NewLicitacao_ReturnsOk_IfSuccess()
        {
            var user = new Utilizador
            {
                UtilizadorId = 1,
                Nome = "Teste",
                CodigoPostal = "12345",
                Contato = "987654321",
                Email = "teste@example.com",
                Morada = "Rua Teste, 123",
                Password = "password123"
            };

            var leilao = new Leilao
            {
                LeilaoId = 1,
                Estado = "Ativo", // Required field
                Titulo = "Leilão de Teste", // Required field
                MaiorLance = 0
            };

            _context.Utilizador.Add(user);
            _context.Leilao.Add(leilao);
            await _context.SaveChangesAsync();

            var dto = new LicitacaoDTO { LeilaoId = 1, UtilizadorId = 1, Valor = 100 };

            var result = await _controller.NewLicitacao(dto);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(1, ok.Value); // LeilaoId retornado
        }

        [Fact]
        public async Task LeilaoHistory_ReturnsOk_IfLancesExist()
        {
            var user = new Utilizador
            {
                UtilizadorId = 2,
                Nome = "Maria",
                CodigoPostal = "67890",
                Contato = "123456789",
                Email = "maria@example.com",
                Morada = "Rua Maria, 456",
                Password = "password456"
            };

            var leilao = new Leilao
            {
                LeilaoId = 2,
                Estado = "Ativo", // Required field
                Titulo = "Leilão Maria", // Required field
                MaiorLance = 200
            };

            var lic = new Licitacao
            {
                LeilaoId = 2,
                UtilizadorId = 2,
                Valor = 200,
                Utilizador = user
            };

            _context.Utilizador.Add(user);
            _context.Leilao.Add(leilao);
            _context.Licitacao.Add(lic);
            await _context.SaveChangesAsync();

            var result = await _controller.LeilaoHistory(2);

            var ok = Assert.IsType<OkObjectResult>(result);
            var list = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);
            Assert.Single(list);
        }

        [Fact]
        public async Task LeilaoHistory_ReturnsNotFound_IfNoLances()
        {
            var result = await _controller.LeilaoHistory(999); // ID que não existe
            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
