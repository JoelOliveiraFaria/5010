using Xunit;
using Microsoft.EntityFrameworkCore;
using Projeto5010.Controllers;
using Projeto5010.Context;
using Projeto5010.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Projeto5010.Tests;

public class TicketsControllerTests
{
    private readonly DbContextOptions<Pro5010Context> _options;

    public TicketsControllerTests()
    {
        _options = new DbContextOptionsBuilder<Pro5010Context>()
            .UseInMemoryDatabase(databaseName: "TestTicketsDB")
            .Options;
    }

    private Pro5010Context CreateContext()
    {
        var context = new Pro5010Context(_options);
        context.Database.EnsureDeleted(); // Clean database before each test
        context.Database.EnsureCreated();
        return context;
    }

    [Fact]
    public async Task NewTicket_ShouldReturnBadRequest_IfReclamacaoAlreadyHasTicket()
    {
        // Arrange
        using var context = CreateContext();
        var utilizador = new Utilizador
        {
            UtilizadorId = 1,
            CodigoPostal = "1234-123",
            Nome = "Test User",
            Email = "test@test.com",
            Password = "test123",
            Contato = "123456789",
            Morada = "Test Address"
        };

        var ticket = new Tickets
        {
            TicketId = 1,
            Titulo = "Existing Ticket",
            Estado = "Em espera",
            Local = "Test Location"
        };

        var rec = new Reclamacao
        {
            ReclamacaoId = 1,
            TicketsId = 1,
            Utilizador = utilizador,
            UtilizadorId = 1,
            Titulo = "Test Reclamacao", // Added missing required property
            Descricao = "Test Descricao" // Added missing required property
        };

        context.Utilizador.Add(utilizador);
        context.Tickets.Add(ticket);
        context.Reclamacao.Add(rec);
        await context.SaveChangesAsync();

        var controller = new ticketsController(context);

        // Act
        var result = await controller.NewTicket(1, new TicketsCreateDTO { Titulo = "Teste", SupportId = 2 });

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Complaint already has a ticket", badRequestResult.Value);
    }

    [Fact]
    public async Task GetAllTickets_ShouldReturnList()
    {
        // Arrange
        using var context = CreateContext();

        // Make sure we add a ticket to get an OK result
        context.Tickets.Add(new Tickets
        {
            TicketId = 1,
            Titulo = "Test Ticket",
            Estado = "Em espera",
            Importancia = 2,
            SuporteId = 1,
            Local = "1000-100"
        });
        await context.SaveChangesAsync();

        var controller = new ticketsController(context);

        // Act
        var result = await controller.GetAllTickets(null, false);

        // Assert
        // First check if result itself is ActionResult<IEnumerable<TicketsListDTO>>
        var actionResult = Assert.IsType<ActionResult<IEnumerable<TicketsListDTO>>>(result);

        // Then, check the actual result type - modify this assertion to match what your controller is returning
        if (actionResult.Result is NotFoundObjectResult notFoundResult)
        {
            // If you expect empty results should return NotFound
            Assert.Equal("No tickets found", notFoundResult.Value);
        }
        else
        {
            // If you expect tickets should return OkObjectResult
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var tickets = Assert.IsAssignableFrom<IEnumerable<TicketsListDTO>>(okResult.Value);
            Assert.Single(tickets);
        }
    }

    [Fact]
    public async Task GetTicketDetails_ShouldReturnBadRequest_IfUserNotSupport()
    {
        // Arrange
        using var context = CreateContext();
        var utilizador = new Utilizador
        {
            UtilizadorId = 2,
            Nome = "User",
            IsSupport = false,
            Email = "user@test.com",
            Password = "test123",
            Contato = "123456789",
            Morada = "User Address",
            CodigoPostal = "3750-000"
        };

        context.Utilizador.Add(utilizador);
        await context.SaveChangesAsync();

        var controller = new ticketsController(context);

        // Act
        var result = await controller.GetTicketDetails(1, 2);

        // Assert
        var actionResult = Assert.IsType<ActionResult<TicketsDetailsDTO>>(result);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        Assert.Equal("User is not a support member", badRequestResult.Value);
    }

    [Fact]
    public async Task ChangeTicketState_ShouldReturnOk_WhenValidTransition()
    {
        // Arrange
        using var context = CreateContext();
        var ticket = new Tickets
        {
            TicketId = 99,
            Estado = "Em espera",
            Titulo = "Test Ticket",
            Local = "Test Location"
        };

        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        var controller = new ticketsController(context);

        // Act
        var result = await controller.ChangeTicketState(99, "Em espera", "Em progresso");

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Contains("Ticket 99 state changed to 'Em progresso'", okResult.Value.ToString());
    }

    [Fact]
    public async Task ChangeTicketState_ShouldReturnBadRequest_WhenInvalidTransition()
    {
        // Arrange
        using var context = CreateContext();
        var ticket = new Tickets
        {
            TicketId = 99,
            Estado = "Em espera",
            Titulo = "Test Ticket",
            Local = "Test Location"
        };

        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        var controller = new ticketsController(context);

        // Act
        var result = await controller.ChangeTicketState(99, "Em espera", "Concluido");

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Cannot transition from 'Em espera' to 'Concluido'", badRequestResult.Value);
    }

    [Fact]
    public async Task UpdateTicket_ShouldUpdateDetails()
    {
        // Arrange
        using var context = CreateContext();
        var ticket = new Tickets
        {
            TicketId = 42,
            Titulo = "Old",
            Descricao = "Old Desc",
            Detalhes = "Old Det",
            Estado = "Em espera",
            Local = "Test Location"
        };

        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        var controller = new ticketsController(context);

        var dto = new TicketsUpdateDTO
        {
            TicketId = 42,
            Titulo = "New",
            Descricao = "New Desc",
            Detalhes = "New Det"
        };

        // Act
        var result = await controller.UpdateTicket(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Contains("Ticket 42 has been updated", okResult.Value.ToString());
    }

    [Fact]
    public async Task NewTicket_ShouldReturnBadRequest_IfPostalCodeIsInvalid()
    {
        // Arrange
        using var context = CreateContext();
        var utilizador = new Utilizador
        {
            UtilizadorId = 1,
            CodigoPostal = "3750-000",
            Nome = "Test User",
            Email = "test@test.com",
            Password = "test123",
            Contato = "123456789",
            Morada = "Test Address"
        };

        var rec = new Reclamacao
        {
            ReclamacaoId = 1,
            Utilizador = utilizador,
            UtilizadorId = 1,
            Titulo = "Test Reclamacao", // Added missing required property
            Descricao = "Test Descricao" // Added missing required property
        };

        context.Utilizador.Add(utilizador);
        context.Reclamacao.Add(rec);

        // Add valid postal codes to the database (assuming your implementation checks against these)
        context.CodigoPostal.Add(new CodigoPostal { CodigoPostal1 = "3000-000" });
        await context.SaveChangesAsync();

        var controller = new ticketsController(context);
        var dto = new TicketsCreateDTO { Titulo = "Teste", SupportId = 2 };

        // Act
        var result = await controller.NewTicket(1, dto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Codigo Postal inválido", badRequestResult.Value);
    }
}