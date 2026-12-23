using InsurerPortal.Domain.Users;

namespace InsurerPortal.Tests.Unit.Users;

public class MobileNumberTests
{
    [Theory]
    [InlineData("9876543210", "9876543210")]
    [InlineData("6000000000", "6000000000")]
    [InlineData(" 7123456789 ", "7123456789")]
    [InlineData("09876543210", "9876543210")]
    [InlineData("9876543210,8123456789", "9876543210")]
    [InlineData("5876543210,8123456789", "8123456789")]
    public void Valid_numbers_are_normalised(string raw, string expected)
    {
        Assert.True(MobileNumber.TryNormalize(raw, out var normalised));
        Assert.Equal(expected, normalised);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("5876543210")]
    [InlineData("98765")]
    [InlineData("98765432100")]
    [InlineData("98765abcde")]
    public void Invalid_numbers_are_rejected(string? raw)
    {
        Assert.False(MobileNumber.TryNormalize(raw, out _));
    }

    [Fact]
    public void Mask_shows_only_the_last_three_digits()
    {
        Assert.Equal("****210", MobileNumber.Mask("9876543210"));
    }
}
