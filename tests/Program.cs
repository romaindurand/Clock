using System;

namespace Clock.Tests
{
    internal static class Program
    {
        private static void Main()
        {
            AssertEqual("☀ 00:00", GameClock.Format(0f), "start of day");
            AssertEqual("☀ 21:00", GameClock.Format(1260f / 1800f), "last daytime minute");
            AssertEqual("☾ 21:01", GameClock.Format(1261f / 1800f), "first nighttime minute");
            AssertEqual("☾ 29:59", GameClock.Format(1799f / 1800f), "end of night");
            AssertEqual("☀ 00:00", GameClock.FormatWorldTime(0.15f), "dawn");
            AssertEqual("☀ 21:00", GameClock.FormatWorldTime(0.85f), "dusk");
            AssertEqual("☾ 25:30", GameClock.FormatWorldTime(0f), "midnight");
            AssertEqual("☾ 29:59", GameClock.Format(MathF.BitDecrement(1f)), "greatest valid fraction");
        }

        private static void AssertEqual(string expected, string actual, string name)
        {
            if (actual != expected)
                throw new InvalidOperationException($"{name}: expected '{expected}', got '{actual}'.");
        }
    }
}
