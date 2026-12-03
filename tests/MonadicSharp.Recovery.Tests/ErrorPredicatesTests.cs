using Xunit;

namespace MonadicSharp.Recovery.Tests;

public class ErrorPredicatesTests
{
    [Fact]
    public void HasAnyCode_UsesAnOrdinalIgnoreCaseSnapshot()
    {
        string[] codes = ["AI_TIMEOUT", "AI_RATE_LIMIT", "AI_TIMEOUT"];
        var predicate = ErrorPredicates.HasAnyCode(codes);
        codes[1] = "OTHER";

        Assert.True(predicate(Error.Create("timeout", "ai_timeout")));
        Assert.True(predicate(Error.Create("rate limit", "Ai_Rate_Limit")));
        Assert.False(predicate(Error.Create("unrelated", "OTHER")));
        Assert.False(ErrorPredicates.HasAnyCode()(Error.Create("timeout", "AI_TIMEOUT")));
    }
}
