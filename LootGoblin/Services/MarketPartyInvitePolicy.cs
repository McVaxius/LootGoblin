namespace LootGoblin.Services;

internal static class MarketPartyInvitePolicy
{
    // DAD's native invite order when the recipient's current world is unknown.
    // Home world suggests a route, and the next attempt tries the other one.
    internal static bool UseSameWorldRoute(uint currentWorld, uint homeWorld, int attempt)
        => (currentWorld == homeWorld) == (attempt % 2 == 1);
}
