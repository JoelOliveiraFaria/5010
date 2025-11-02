using Xunit;
using Microsoft.EntityFrameworkCore;
using Projeto5010.Context;
using Projeto5010.Controllers;
using Projeto5010.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Projeto5010.Tests
{
    public class LeilaoControllerTests
    {
        private readonly Pro5010Context _context;
        private readonly leiloesController _controller;

        public LeilaoControllerTests()
        {
            var options = new DbContextOptionsBuilder<Pro5010Context>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new Pro5010Context(options);
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();

            SeedDatabase(_context);

            _controller = new leiloesController(_context);
        }

        private void SeedDatabase(Pro5010Context context)
        {
            var user1 = new Utilizador
            {
                UtilizadorId = 1,
                Nome = "User1",
                CodigoPostal = "1234-001",
                Contato = "912345678",
                Email = "user1@example.com",
                Morada = "Rua Exemplo",
                Password = "1234"
            };

            var user2 = new Utilizador
            {
                UtilizadorId = 2,
                Nome = "User2",
                CodigoPostal = "9999-999",
                Contato = "911111111",
                Email = "user2@example.com",
                Morada = "Rua Secundária",
                Password = "abcd"
            };

            var leilao = new Leilao
            {
                LeilaoId = 1,
                Titulo = "Teste",
                Descricao = "Descricao",
                Valor = 100,
                MaiorLance = 120,
                Estado = "Ativo",
                DataInicio = DateOnly.FromDateTime(DateTime.Now),
                Duracao = 5,
                UtilizadorId = 1
            };

            context.Utilizador.AddRange(user1, user2);
            context.Leilao.Add(leilao);
            context.SaveChanges();
        }

        [Fact]
        public async Task GetItemAuctions_ShouldReturnOk_WhenUserMatchesPostalCode()
        {
            var result = await _controller.GetItemAuctions(1, 1);

            // Accessing the Result property to get the actual response type
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var leilao = Assert.IsType<LeilaoFullDTO>(ok.Value);

            // Assert the values
            Assert.Equal(1, leilao.LeilaoId);
            Assert.Equal("Teste", leilao.Titulo);
        }


        [Fact]
        public async Task GetItemAuctions_ShouldReturnBadRequest_WhenUserIsFromDifferentPostalCode()
        {
            var result = await _controller.GetItemAuctions(1, 2);

            // The result here is ActionResult<LeilaoFullDTO>, so we need to check its 'Result' property
            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);  // Accessing 'Result' property

            // Checking if the value is as expected
            Assert.Equal("User is not from the same postal code", badRequest.Value);
        }

        [Fact]
        public async Task GetItemAuctions_ShouldReturnNotFound_WhenUserDoesNotExist()
        {
            var result = await _controller.GetItemAuctions(1, 999);

            // The result is of type ActionResult<LeilaoFullDTO>, so we need to check the 'Result' property
            var notFound = Assert.IsType<NotFoundObjectResult>(result.Result); // Accessing 'Result' property

            // Checking if the value is as expected
            Assert.Equal("Couldn't find user's Postal Code", notFound.Value);
        }

        [Fact]
        public async Task GetItemAuctions_ShouldReturnNotFound_WhenAuctionDoesNotExist()
        {
            // Act: Attempt to fetch an auction that doesn't exist
            var result = await _controller.GetItemAuctions(1000, 1);

            // Accessing the Result property to get the actual response type
            var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);

            // Assert that the error message is as expected
            Assert.Equal("Auction not found", notFound.Value);
        }


        [Fact]
        public async Task EndAuction_ShouldReturnNotFound_WhenAuctionDoesNotExist()
        {
            var result = await _controller.EndAuction(999);
            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Auction not found", notFound.Value);
        }

        [Fact]
        public async Task EndAuction_ShouldChangeEstadoToFechado()
        {
            // Arrange: Prepare the auction with the 'Ativo' state
            var leilao = _context.Leilao.Find(1);
            if (leilao != null)
            {
                leilao.Estado = "Ativo";
                _context.SaveChanges();
            }

            // Act: End the auction
            var result = await _controller.EndAuction(1);
            var ok = Assert.IsType<OkObjectResult>(result);

            // Assert: Check if the auction's state changed to 'Fechado'
            var updatedLeilao = _context.Leilao.Find(1);
            Assert.Equal("Fechado", updatedLeilao?.Estado);
        }



        [Fact]
        public async Task CreateLeilaoWithImages_ShouldReturnBadRequest_WhenLeilaoDTOIsNull()
        {
            var result = await _controller.CreateLeilaoWithImages(null);
            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}
