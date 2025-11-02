using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto5010.Context;
using Projeto5010.Controllers;
using Projeto5010.Models;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Projeto5010.Tests
{
    public class AngariacaoControllerTests
    {
        private readonly Pro5010Context _context;
        private readonly angariacaoController _controller;

        public AngariacaoControllerTests()
        {
            var options = new DbContextOptionsBuilder<Pro5010Context>()
                .UseInMemoryDatabase("AngariacaoTestDb")
                .Options;

            _context = new Pro5010Context(options);
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();
            SeedDatabase(_context);

            _controller = new angariacaoController(_context);
        }

        private void SeedDatabase(Pro5010Context context)
        {
            context.Utilizador.AddRange(
                new Utilizador
                {
                    UtilizadorId = 1,
                    Nome = "User 1",
                    CodigoPostal = "1000-000",
                    Contato = "912345678",
                    Email = "user1@email.com",
                    Morada = "Rua A, Lisboa",
                    Password = "test123"
                },
                new Utilizador
                {
                    UtilizadorId = 2,
                    Nome = "User 2",
                    CodigoPostal = "9999-999",
                    Contato = "912345678",
                    Email = "user2@email.com",
                    Morada = "Rua B, Lisboa",
                    Password = "test123"
                }
            );

            context.Angariacao.Add(new Angariacao
            {
                AngariacaoId = 1,
                Titulo = "Auction 1",
                Descricao = "Description",
                ValorMeta = 1000,
                Estado = "Ativo",
                DataInicio = DateOnly.FromDateTime(DateTime.Now),
                Duracao = 30,
                UtilizadorId = 1
            });

            context.SaveChanges();
        }

        #region Create Angariacao Tests

        [Fact]
        public async Task CreateAngariacao_ReturnsBadRequest_WhenDataIsMissing()
        {
            var result = await _controller.CreateAngariacaoWithImages(null);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task CreateAngariacao_ReturnsBadRequest_WhenValorMetaIsNegative()
        {
            var newAng = new AngariacaoCreateDTO
            {
                Titulo = "Test",
                Descricao = "Test",
                ValorMeta = -1000,
                Duracao = 30,
                DataInicio = DateOnly.FromDateTime(DateTime.Now),
                UtilizadorId = 1
            };

            var result = await _controller.CreateAngariacaoWithImages(newAng);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task CreateAngariacao_ReturnsOk_WhenCreatedSuccessfully()
        {
            var newAng = new AngariacaoCreateDTO
            {
                Titulo = "Test Auction",
                Descricao = "Test Description",
                ValorMeta = 1000,
                Duracao = 30,
                DataInicio = DateOnly.FromDateTime(DateTime.Now.AddDays(1)),
                UtilizadorId = 1
            };

            var result = await _controller.CreateAngariacaoWithImages(newAng);
            var okResult = Assert.IsType<OkObjectResult>(result);
            var angId = Assert.IsType<int>(okResult.Value);
            Assert.True(angId > 0);
        }

        #endregion

        #region Get Angariacao Tests

        [Fact]
        public async Task GetAngariacao_ReturnsBadRequest_WhenUserIsNotFromSamePostalCode()
        {
            var result = await _controller.GetAngariacao(1, 2); // User ID 2 tem CP diferente
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task GetAngariacao_ReturnsNotFound_WhenAngariacaoDoesNotExist()
        {
            var result = await _controller.GetAngariacao(999, 1);
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetAngariacao_ReturnsBadRequest_WhenUserDoesNotExist()
        {
            var result = await _controller.GetAngariacao(1, 9999); // Utilizador não existe
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task GetAngariacao_ReturnsOk_WhenAngariacaoExists()
        {
            var result = await _controller.GetAngariacao(1, 1); // OK
            var okResult = Assert.IsType<OkObjectResult>(result);

            // Ensure that the value is an anonymous type, not a Dictionary
            var data = okResult.Value;

            // Check if the "angariacao" key exists
            var containsAngariacao = data.GetType().GetProperties()
                                         .Any(p => p.Name == "angariacao");
            Assert.True(containsAngariacao);
        }

        #endregion

        #region Update Angariacao Tests

        [Fact]
        public async Task UpdateAngariacao_ReturnsBadRequest_WhenIdsDontMatch()
        {
            var angariacao = new Angariacao { AngariacaoId = 2, Titulo = "Updated" };
            var result = await _controller.PutAngariacao(1, angariacao);
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task UpdateAngariacao_ReturnsNoContent_WhenUpdatedSuccessfully()
        {
            var angariacao = await _context.Angariacao.FirstOrDefaultAsync(a => a.AngariacaoId == 1);
            angariacao.Titulo = "Updated Title";

            var result = await _controller.PutAngariacao(1, angariacao);
            Assert.IsType<NoContentResult>(result);
        }

        #endregion

        #region End Auction Tests

        [Fact]
        public async Task EndAuction_ReturnsNotFound_WhenAuctionDoesNotExist()
        {
            var result = await _controller.EndAng(999);
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task EndAuction_ReturnsOk_WhenAuctionEndedSuccessfully()
        {
            // Arrange: Ensure the auction exists and is in a state that can be ended
            var auctionId = 1;

            // Ensure the auction exists in the database before trying to end it
            var auction = await _context.Angariacao.FirstOrDefaultAsync(a => a.AngariacaoId == auctionId);

            // If the auction doesn't exist, add it for the test
            if (auction == null)
            {
                auction = new Angariacao
                {
                    AngariacaoId = auctionId,
                    Estado = "Ativo",
                    DataInicio = DateOnly.FromDateTime(DateTime.Now)
                };
                _context.Angariacao.Add(auction);
                await _context.SaveChangesAsync();  // Ensure it's saved and tracked
            }

            // Detach the auction to ensure no conflict during the update
            _context.Entry(auction).State = EntityState.Detached;

            // Act: Call the EndAuction method
            var result = await _controller.EndAng(auctionId);

            // Assert: Ensure the result is Ok with the expected message
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Angariacao ended successfully", okResult.Value);
        }

        #endregion
    }
}
