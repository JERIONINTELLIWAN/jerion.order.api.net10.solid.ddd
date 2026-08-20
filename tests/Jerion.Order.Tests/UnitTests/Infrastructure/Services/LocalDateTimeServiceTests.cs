using System;
using FluentAssertions;
using Jerion.Order.Infrastructure.Services;
using Xunit;
using Xunit.Categories;

namespace Jerion.Order.Tests.UnitTests.Infrastructure.Services;

[UnitTest]
public class LocalDateTimeServiceTests
{
    [Fact]
    public void Sould_ReturnDateNow()
    {
        // Arrange
        var dateTimeService = CreateDateTime();

        // Act
        var actual = dateTimeService.Now;

        // Assert
        actual.Should().BeSameDateAs(DateTime.Now);
    }

    private static DateTimeService CreateDateTime() => new();
}