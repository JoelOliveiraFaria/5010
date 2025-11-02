using Xunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Projeto5010.Context;
using Projeto5010.Controllers;
using Projeto5010.Models;
using System.Threading.Tasks;

namespace Projeto5010.Tests
{
    public class DoacaoControllerTests
    {
        private readonly Pro5010Context _context;
        private readonly doacaoController _controller;

        public DoacaoControllerTests()
        {
            var options = new DbContextOptionsBuilder<Pro5010Context>()
                .UseInMemoryDatabase("DoacaoTestDb")
                .Options;

            _context = new Pro5010Context(options);
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();
            SeedDatabase(_context);

            _controller = new doacaoController(_context);
        }

        private void SeedDatabase(Pro5010Context context)
        {
            context.Utilizador.Add(new Utilizador
            {
                UtilizadorId = 1,
                Nome = "Doente",
                CodigoPostal = "1000-000",
                Contato = "912345678",
                Email = "doente@email.com",
                Morada = "Rua A, Lisboa",
                Password = "test123"
            });

            context.Angariacao.Add(new Angariacao
            {
                AngariacaoId = 1,
                Titulo = "Ajuda Animal",
                Descricao = "Descricao",
                Estado = "Ativo",
                ValorAtual = 100
            });

            context.SaveChanges();
        }

        [Fact]
        public async Task NewDonation_ReturnsBadRequest_WhenNull()
        {
            var result = await _controller.NewDonation(null);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task NewDonation_ReturnsOk_WithValidDonation()
        {
            var dto = new DoacaoDTO
            {
                Valor = 50,
                UtilizadorId = 1,
                AngariacaoId = 1
            };

            var result = await _controller.NewDonation(dto);
            var ok = Assert.IsType<OkObjectResult>(result);

            var donationId = Assert.IsType<int>(ok.Value);
            Assert.True(donationId > 0);

            var updatedAng = await _context.Angariacao.FindAsync(1);
            Assert.Equal(150, updatedAng.ValorAtual);
        }

        [Fact]
        public async Task NewDonation_SkipsAngariacaoUpdate_WhenNotFound()
        {
            var dto = new DoacaoDTO
            {
                Valor = 20,
                UtilizadorId = 1,
                AngariacaoId = 999 // ID inexistente
            };

            var result = await _controller.NewDonation(dto);
            var ok = Assert.IsType<OkObjectResult>(result);
            var doacaoId = Assert.IsType<int>(ok.Value);

            var doacao = await _context.Doacao.FindAsync(doacaoId);
            Assert.Equal(20, doacao.Valor);
        }
    }
}
