using InsurerPortal.Infrastructure.Security.Auth;

namespace InsurerPortal.Tests.Unit.Auth;

public class LegacyPasswordEncoderTests
{
    private static readonly LegacyPasswordEncoder Encoder = new();

    [Fact]
    public void Encode_SingleCharacter_MatchesLegacyOutput()
    {
        Assert.Equal("2662", Encoder.Encode("A"));
    }

    [Fact]
    public void Encode_TwoCharacters_MatchesLegacyOutput()
    {
        Assert.Equal("26623002", Encoder.Encode("Ab"));
    }

    [Fact]
    public void Encode_EmptyString_ReturnsEmpty()
    {
        Assert.Equal(string.Empty, Encoder.Encode(string.Empty));
    }
}
