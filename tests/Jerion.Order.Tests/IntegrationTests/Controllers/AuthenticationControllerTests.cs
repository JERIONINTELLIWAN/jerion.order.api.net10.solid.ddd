using System;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Jerion.Order.Application.Requests.AuthenticationRequests;
using Jerion.Order.Application.Responses;
using Jerion.Order.Domain.Entities;
using Jerion.Order.Domain.ValueObjects;
using Jerion.Order.Infrastructure.Data.Context;
using Jerion.Order.Shared.Abstractions;
using Jerion.Order.Shared.Extensions;
using Jerion.Order.Tests.Extensions;
using Xunit;
using Xunit.Categories;

namespace Jerion.Order.Tests.IntegrationTests.Controllers;

[IntegrationTest]
public class AuthenticationControllerTests
{
    [Fact]
    public async Task Devera_RetornarResultadoSucessoComToken_AoAutenticar()
    {
        // Arrange
        const string endpoint = "/api/auth/authenticate";
        const string nome = "Jerion Intelliwan";
        const string email = "jerionc@gmail.com";
        const string senha = "a senha aqui tua";

        await using var webApplicationFactory = CreateWebApplication((serviceScope) =>
        {
            var context = serviceScope.ServiceProvider.GetRequiredService<JerionContext>();
            var hashService = serviceScope.ServiceProvider.GetRequiredService<IHashService>();
            var usuario = new Usuario(nome, new Email(email), hashService.Hash(senha));
            context.Add(usuario);
            context.SaveChanges();
        });

        using var httpClient = webApplicationFactory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var request = new LogInRequest(email, senha);
        using var httpContent = new StringContent(request.ToJson(), Encoding.UTF8, MediaTypeNames.Application.Json);

        // Act
        var act = await httpClient.PostAsync<TokenResponse>(endpoint, httpContent);

        // Assert
        act.Should().NotBeNull();
        act.AccessToken.Should().NotBeNullOrWhiteSpace();
        act.RefreshToken.Should().NotBeNullOrWhiteSpace();
        act.ExpiresIn.Should().BePositive();
        act.Expiration.Should().BeAfter(act.Created);
        act.Created.Should().BeSameDateAs(DateTime.Now);
    }

    private static WebApplicationFactory<Program> CreateWebApplication(Action<IServiceScope> configureServiceScope)
    {
        var factory = new WebApplicationFactory<Program>()
             .WithWebHostBuilder(hostBuilder => hostBuilder.ConfigureLogging(logging => logging.ClearProviders()));

        using var serviceScope = factory.Services.CreateScope();

        configureServiceScope.Invoke(serviceScope);

        return factory;
    }
}