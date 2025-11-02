using Xunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Projeto5010.Context;
using Projeto5010.Controllers;
using Projeto5010.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Projeto5010.Tests
{
    public class CodigoPostalControllerTests
    {
        private readonly Pro5010Context _context;
        private readonly CodigoPostalController _controller;

        public CodigoPostalControllerTests()
        {
            var options = new DbContextOptionsBuilder<Pro5010Context>()
                .UseInMemoryDatabase("CodigoPostalTestDb")
                .Options;

            _context = new Pro5010Context(options);
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();
            SeedDatabase(_context);

            _controller = new CodigoPostalController(_context);
        }

        private void SeedDatabase(Pro5010Context context)
        {
            context.CodigoPostal.Add(new CodigoPostal
            {
                CodigoPostal1 = "1000-000",
                LocalidadeId = 1
            });

            context.Localidade.Add(new Localidade
            {
                LocalidadeId = 1,
                Nome = "Lisboa",
                DistritoId = 1
            });

            context.Distrito.Add(new Distrito
            {
                DistritoId = 1,
                Nome = "Lisboa"
            });

            context.SaveChanges();
        }

        [Fact]
        public async Task GetCodigoPostal_ReturnsBadRequest_WhenNull()
        {
            var result = await _controller.GetCodigoPostal(null);

            var badRequest = Assert.IsType<BadRequestResult>(result.Result);
        }


        [Fact]
        public async Task GetCodigoPostal_ReturnsNotFound_WhenCodigoPostalDoesNotExist()
        {
            var result = await _controller.GetCodigoPostal("9999-999");

            var notFound = Assert.IsType<NotFoundResult>(result.Result); // Check the inner result
        }


        [Fact]
        public async Task GetCodigoPostal_ReturnsOk_WhenCodigoPostalExists()
        {
            var result = await _controller.GetCodigoPostal("1000-000");

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var codigo = Assert.IsType<string>(okResult.Value);
            Assert.Equal("1000-000", codigo);
        }


        [Fact]
        public async Task GetFullAddress_ReturnsNotFound_WhenCodigoPostalDoesNotExist()
        {
            var result = await _controller.GetFullAddress("9999-999");

            // Access the Result property of the action result
            var notFoundResult = Assert.IsType<NotFoundResult>(result.Result);

            // Verify that it's a NotFoundResult
            Assert.Equal(404, notFoundResult.StatusCode);
        }


        [Fact]
        public async Task GetFullAddress_ReturnsAddress_WhenCodigoPostalExists()
        {
            var result = await _controller.GetFullAddress("1000-000");

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            dynamic address = okResult.Value;

            Assert.Equal("Lisboa", address.localidade);
            Assert.Equal("Lisboa", address.distrito);
        }



        [Fact]
        public async Task GetFullAddress_ReturnsPartialAddress_WhenDistritoIsEmpty()
        {
            // Adding data for the test
            _context.Localidade.Add(new Localidade
            {
                LocalidadeId = 2,
                Nome = "Porto",
                DistritoId = 2
            });

            _context.Distrito.Add(new Distrito
            {
                DistritoId = 2,
                Nome = ""  // Empty distrito name
            });

            _context.CodigoPostal.Add(new CodigoPostal
            {
                CodigoPostal1 = "2000-000",
                LocalidadeId = 2
            });

            await _context.SaveChangesAsync();

            // Perform the test by calling the controller method
            var result = await _controller.GetFullAddress("2000-000");

            // We expect a NotFoundResult when distrito's name is empty
            Assert.IsType<NotFoundResult>(result.Result);
        }


    }
}
