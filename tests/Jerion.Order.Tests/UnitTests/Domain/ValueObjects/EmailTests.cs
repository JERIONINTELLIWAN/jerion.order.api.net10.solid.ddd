using FluentAssertions;
using Jerion.Order.Domain.ValueObjects;
using Xunit;
using Xunit.Categories;

namespace Jerion.Order.Tests.UnitTests.Domain.ValueObjects;

[UnitTest]
public class EmailTests
{
    [Fact]
    public void Should_TrimAndLowerAddress_WhenInstantiateEmail()
    {
        // Arrange
        const string emailAddress = "  antoinho@Hotmail.com.tt  ";
        const string expected = "antoinho@hotmail.com.tt";

        // Act
        var actual = new Email(emailAddress);

        // Assert
        actual.Should().NotBeNull();
        actual.Address.Should().NotBeNullOrWhiteSpace().And.Be(expected);
    }
}