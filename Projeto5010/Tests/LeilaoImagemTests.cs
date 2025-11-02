using Xunit;
using Microsoft.EntityFrameworkCore;
using Projeto5010.Context;
using Projeto5010.Controllers;
using Projeto5010.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;
using System.Text;
using System.Linq;

public class LeilaoImagemControllerTests
{
    private readonly Pro5010Context _context;
    private readonly leilaoImagemController _controller;

    public LeilaoImagemControllerTests()
    {
        var options = new DbContextOptionsBuilder<Pro5010Context>()
            .UseInMemoryDatabase("LeilaoImagemTestDb")
            .Options;

        _context = new Pro5010Context(options);
        _context.Database.EnsureCreated();
        _controller = new leilaoImagemController(_context);
    }

    [Fact]
    public async Task UploadLeilaoImage_ReturnsBadRequest_WhenFileIsNull()
    {
        var result = await _controller.UploadLeilaoImage(null, 1);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UploadLeilaoImage_ReturnsOk_WhenFileIsValid()
    {
        var leilaoId = 10;
        var content = "fake image content";
        var fileName = "test.jpg";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));
        var file = new FormFile(stream, 0, stream.Length, "file", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/jpeg"
        };

        var result = await _controller.UploadLeilaoImage(file, leilaoId);
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
    }

    [Fact]
    public async Task GetLeilaoImagem_ReturnsNotFound_WhenImageDoesNotExist()
    {
        var result = await _controller.GetLeilaoImagem(999);

        // Access the Result property to get the actual response type
        var notFound = Assert.IsType<NotFoundResult>(result.Result);

        // Optionally, assert that the status code is correct (404 in this case)
        Assert.Equal(404, notFound.StatusCode);
    }


    [Fact]
    public async Task GetLeilaoImagem_ReturnsOk_WhenImageExists()
    {
        var img = new LeilaoImagem { LeilaoId = 99, Path = "imgs_leilao/test99.jpg" };
        _context.LeilaoImagem.Add(img);
        await _context.SaveChangesAsync();

        var result = await _controller.GetLeilaoImagem(99);

        // Accessing Result because return type is ActionResult<string>
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Contains("test99.jpg", ok.Value.ToString());
    }


    [Fact]
    public async Task DeleteLeilaoImagem_ReturnsNotFound_IfImageNotFound()
    {
        var ctrl = new leilaoImagemController(_context);
        var result = await ctrl.DeleteLeilaoImagem(9999);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task DeleteLeilaoImagem_ReturnsNoContent_IfSuccess()
    {
        var img = new LeilaoImagem { LeilaoId = 77, Path = "imgs_leilao/test_delete.jpg" };
        _context.LeilaoImagem.Add(img);
        await _context.SaveChangesAsync();

        var result = await _controller.DeleteLeilaoImagem(77);
        Assert.IsType<NoContentResult>(result);
    }
}
