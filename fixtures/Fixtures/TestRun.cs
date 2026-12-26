namespace Fixtures;

internal static class TestRun
{
    internal static long Id { get; } = DateTimeOffset.UtcNow.UtcTicks;
}
