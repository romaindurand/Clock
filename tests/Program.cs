using System;

namespace Clock.Tests
{
    internal static class Program
    {
        private static void Main()
        {
            AssertEqual("00:00", GameClock.Format(0f), "start of day");
            AssertEqual("21:00", GameClock.Format(1260f / 1800f), "last daytime minute");
            AssertEqual("21:01", GameClock.Format(1261f / 1800f), "first nighttime minute");
            AssertEqual("29:59", GameClock.Format(1799f / 1800f), "end of night");
            AssertEqual("00:00", GameClock.FormatWorldTime(0.25f), "dawn");
            AssertEqual("21:00", GameClock.FormatWorldTime(0.75f), "dusk");
            AssertEqual("21:01", GameClock.FormatWorldTime(0.751f), "first world nighttime minute");
            AssertEqual("25:30", GameClock.FormatWorldTime(0f), "midnight");
            AssertEqual("29:59", GameClock.FormatWorldTime(MathF.BitDecrement(0.25f)), "end of world night");
            AssertFalse(GameClock.IsNight(1260f / 1800f), "last daytime minute");
            AssertTrue(GameClock.IsNight(1261f / 1800f), "first nighttime minute");
            AssertFalse(GameClock.IsWorldNight(0.75f), "world dusk");
            AssertTrue(GameClock.IsWorldNight(0.751f), "world night");
            AssertEqual(-21f, ClockLayout.GetIconYOffset(36f), "NoMap icon alignment");
            AssertEqual(-15f, ClockLayout.GetIconYOffset(24f), "minimap icon alignment");
        }

        private static void AssertEqual(string expected, string actual, string name)
        {
            if (actual != expected)
                throw new InvalidOperationException($"{name}: expected '{expected}', got '{actual}'.");
        }

        private static void AssertEqual(float expected, float actual, string name)
        {
            if (actual != expected)
                throw new InvalidOperationException($"{name}: expected '{expected}', got '{actual}'.");
        }

        private static void AssertFalse(bool actual, string name)
        {
            if (actual)
                throw new InvalidOperationException($"{name}: expected false.");
        }

        private static void AssertTrue(bool actual, string name)
        {
            if (!actual)
                throw new InvalidOperationException($"{name}: expected true.");
        }
    }
}
