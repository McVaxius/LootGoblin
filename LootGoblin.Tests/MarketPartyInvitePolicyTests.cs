using LootGoblin.Services;
using Xunit;

namespace LootGoblin.Tests;

public sealed class MarketPartyInvitePolicyTests
{
    [Theory]
    [InlineData(42u, 42u, 1, true)]
    [InlineData(42u, 42u, 2, false)]
    [InlineData(42u, 43u, 1, false)]
    [InlineData(42u, 43u, 2, true)]
    [InlineData(42u, 43u, 3, false)]
    public void UsesDadNativeInviteOrderWhenCurrentWorldIsUnknown(
        uint currentWorld, uint homeWorld, int attempt, bool sameWorld)
        => Assert.Equal(sameWorld, MarketPartyInvitePolicy.UseSameWorldRoute(currentWorld, homeWorld, attempt));
}
