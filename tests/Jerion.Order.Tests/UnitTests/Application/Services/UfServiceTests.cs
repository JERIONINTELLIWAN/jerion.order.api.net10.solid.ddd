using System.Threading.Tasks;
using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Jerion.Order.Application.Mapper;
using Jerion.Order.Application.Services;
using Jerion.Order.Infrastructure.Data.Repositories;
using Jerion.Order.Tests.Constants;
using Jerion.Order.Tests.Extensions;
using Jerion.Order.Tests.Fixtures;
using Xunit;
using Xunit.Categories;

namespace Jerion.Order.Tests.UnitTests.Application.Services;

[UnitTest]
public class UfServiceTests(EfSqliteFixture fixture) : IClassFixture<EfSqliteFixture>
{
    [Fact]
    public async Task Devera_RetornarResultadoSucessoComEstados_AoObterTodos()
    {
        // Arrange
        var service = CriarServico();

        // Act
        var actual = await service.ObterTodosAsync();

        // Assert
        actual.Should().NotBeNull();
        actual.IsSuccess.Should().BeTrue();
        actual.Value.Should().NotBeNullOrEmpty()
            .And.OnlyHaveUniqueItems()
            .And.HaveCount(Totais.Ufs)
            .And.Subject.ForEach(e =>
            {
                e.Uf.Should().NotBeNullOrWhiteSpace().And.HaveLength(2);
                e.Regiao.Should().NotBeNullOrWhiteSpace();
                e.Nome.Should().NotBeNullOrWhiteSpace();
            });
    }

    private UfService CriarServico()
    {
        var mapper = new Mapper(new MapperConfiguration(cfg => cfg.AddProfile<DomainToResponseMapper>(), new NullLoggerFactory()));
        var repositorio = new UfRepository(fixture.Context);
        return new UfService(mapper, repositorio);
    }
}