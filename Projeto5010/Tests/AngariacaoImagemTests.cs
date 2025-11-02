using Xunit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto5010.Context;
using Projeto5010.Controllers;
using Projeto5010.Models;
using Moq;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Projeto5010.Tests
{
    public class AngariacaoImagemControllerTests
    {
        private readonly Pro5010Context _context;
        private readonly AngariacaoImagemController _controller;

        public AngariacaoImagemControllerTests()
        {
            var options = new DbContextOptionsBuilder<Pro5010Context>()
                .UseInMemoryDatabase("AngariacaoImagemTestDb")
                .Options;

            _context = new Pro5010Context(options);
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();
            SeedDatabase(_context);

            _controller = new AngariacaoImagemController(_context);
        }

        private void SeedDatabase(Pro5010Context context)
        {
            context.AngariacaoImagem.Add(new AngariacaoImagem
            {
                AngariacaoId = 1,
                Path = "imgs_ang/1.jpg"
            });

            context.SaveChanges();
        }

        [Fact]
        public async Task UploadAngariacaoImage_ReturnsBadRequest_WhenNoFileUploaded()
        {
            var result = await _controller.UploadAngariacaoImage(null, 1);
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("No file uploaded.", badRequest.Value);
        }

        [Fact]
        public async Task UploadAngariacaoImage_ReturnsOk_WhenFileUploadedSuccessfully()
        {
            var fileMock = new Mock<IFormFile>();
            var fileContent = "Test file content";
            var fileName = "test.jpg";
            var fileStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(fileContent));

            fileMock.Setup(f => f.OpenReadStream()).Returns(fileStream);
            fileMock.Setup(f => f.FileName).Returns(fileName);
            fileMock.Setup(f => f.Length).Returns(fileStream.Length);

            var result = await _controller.UploadAngariacaoImage(fileMock.Object, 1);

            var okResult = Assert.IsType<OkObjectResult>(result);

            // Como o controller retorna tipo anônimo, usa-se dynamic
            dynamic response = okResult.Value;

            Assert.NotNull(response);
            Assert.NotNull(response.path);
            Assert.StartsWith("imgs_ang/", (string)response.path);
        }

        [Fact]
        public async Task GetAngariacaoImagem_ReturnsNotFound_WhenImageDoesNotExist()
        {
            var result = await _controller.GetAngariacaoImagem(999);  // ID inexistente

            // O método retorna ActionResult<string>, então resultado está em .Result
            var notFound = Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetAngariacaoImagem_ReturnsOk_WhenImageExists()
        {
            var result = await _controller.GetAngariacaoImagem(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var imageUrl = Assert.IsType<string>(okResult.Value);
            Assert.Contains("http://localhost:5218/images/ang/1.jpg", imageUrl);
        }
    }
}
