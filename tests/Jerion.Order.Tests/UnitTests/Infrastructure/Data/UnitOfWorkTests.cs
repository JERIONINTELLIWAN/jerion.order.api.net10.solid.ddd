using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Jerion.Order.Domain.Entities;
using Jerion.Order.Infrastructure.Data;
using Jerion.Order.Infrastructure.Data.Context;
using Jerion.Order.Tests.Fixtures;
using Xunit;
using Xunit.Categories;

namespace Jerion.Order.Tests.UnitTests.Infrastructure.Data;

[UnitTest]
public class UnitOfWorkTests(EfSqliteFixture fixture) : IClassFixture<EfSqliteFixture>
{
    [Fact]
    public async Task Should_ReturnRowsAffected_WhenSaveChanges()
    {
        // Arrange
        var unitOfWork = CreateUoW();
        var context = GetContext();
        context.Add(new Regiao("Meio-Oeste"));

        // Act
        var actual = await unitOfWork.CommitAsync();

        // Assert
        actual.Should().BePositive();
    }

    [Fact]
    public async Task Should_ThrowsException_WhenSaveChanges()
    {
        // Arrange
        var unitOfWork = CreateUoW();
        var context = GetContext();
        context.AddRange(new Regiao("Sul"), new Regiao("Sul")); // Duplicate Index

        // Act
        Func<Task> actual = async () => await unitOfWork.CommitAsync();

        // Assert
        await actual.Should().ThrowAsync<Exception>();
    }

    private JerionContext GetContext()
    {
        fixture.Context.ChangeTracker.Clear();
        return fixture.Context;
    }

    private UnitOfWork CreateUoW() => new(fixture.Context, Substitute.For<ILogger<UnitOfWork>>());
}