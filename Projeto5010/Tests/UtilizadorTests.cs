using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Projeto5010.Controllers;
using Projeto5010.Context;
using Projeto5010.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace Projeto5010.Tests
{
    public class UtilizadorControllerTests
    {
        private readonly DbContextOptions<Pro5010Context> _dbOptions;
        private readonly IConfiguration _configuration;

        public UtilizadorControllerTests()
        {
            _dbOptions = new DbContextOptionsBuilder<Pro5010Context>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var configMock = new Mock<IConfiguration>();
            var jwtSection = new Mock<IConfigurationSection>();
            jwtSection.Setup(x => x["Key"]).Returns("x9Pq3Lz@Gf!b7Vm#Ks2wQeR8Yu1NtDc5");
            jwtSection.Setup(x => x["Issuer"]).Returns("testIssuer");
            jwtSection.Setup(x => x["Audience"]).Returns("testAudience");
            jwtSection.Setup(x => x["ExpiresInMinutes"]).Returns("60");

            configMock.Setup(x => x.GetSection("JwtSettings")).Returns(jwtSection.Object);

            _configuration = configMock.Object;
        }

        [Fact]
        public async Task SignUp_ShouldReturnOk_WhenUserCreated()
        {
            using var context = new Pro5010Context(_dbOptions);

            context.CodigoPostal.Add(new CodigoPostal { CodigoPostal1 = "3750-000" });
            await context.SaveChangesAsync();

            var controller = new UtilizadorController(context, _configuration);

            var newUser = new UtilizadorDTO
            {
                Nome = "Joao",
                Idade = 25,
                Contato = "912345678",
                Email = "joao@mail.com",
                Password = "password",
                Morada = "Rua A",
                CodigoPostal = "3750-000"
            };

            var result = await controller.SignUp(newUser);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task Login_ShouldReturnUnauthorized_WhenInvalidCredentials()
        {
            using var context = new Pro5010Context(_dbOptions);
            var controller = new UtilizadorController(context, _configuration);

            var login = new Login { Email = "fake@mail.com", Password = "wrongpass" };
            var result = await controller.Login(login);

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task UpdateProfile_ShouldReturnNotFound_WhenUserDoesNotExist()
        {
            using var context = new Pro5010Context(_dbOptions);
            var controller = new UtilizadorController(context, _configuration);

            var newUser = new UtilizadorDTO
            {
                Email = "updated@mail.com",
                Password = "newpass",
                Contato = "912345679",
                Morada = "Rua Nova",
                CodigoPostal = "3750-000"
            };

            var result = await controller.UpdateProfile(999, newUser);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetProfile_ShouldReturnUser_WhenUserExists()
        {
            using var context = new Pro5010Context(_dbOptions);
            var user = new Utilizador
            {
                Nome = "Maria",
                Email = "maria@mail.com",
                Password = BCrypt.Net.BCrypt.HashPassword("1234"),
                Contato = "987654321",
                Morada = "Rua B",
                CodigoPostal = "3750-000"
            };
            context.Utilizador.Add(user);
            await context.SaveChangesAsync();

            var controller = new UtilizadorController(context, _configuration);
            var actionResult = await controller.GetProfile(user.UtilizadorId);

            // Get the Result property from the ActionResult<UtilizadorDTO>
            var result = actionResult.Result;

            // Now check that the Result is an OkObjectResult
            var okResult = Assert.IsType<OkObjectResult>(result);

            // Verify the Value is the expected UtilizadorDTO
            var userDto = Assert.IsType<UtilizadorDTO>(okResult.Value);

            // Verify the properties
            Assert.Equal(user.Nome, userDto.Nome);
            Assert.Equal(user.Email, userDto.Email);
            Assert.Equal(user.Contato, userDto.Contato);
            Assert.Equal(user.Morada, userDto.Morada);
            Assert.Equal(user.CodigoPostal, userDto.CodigoPostal);
        }
    }
}
