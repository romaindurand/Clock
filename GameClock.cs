using System;

namespace Clock
{
    internal static class GameClock
    {
        private const int CycleSeconds = 30 * 60;
        private const int NightStartsAtSecond = 21 * 60 + 1;
        private const float DawnFraction = 0.15f;

        internal static string Format(float dayFraction)
        {
            int seconds = (int)Math.Floor(Math.Max(0f, Math.Min(dayFraction, 0.999999f)) * CycleSeconds);
            string icon = seconds < NightStartsAtSecond ? "☀" : "☾";
            return string.Format("{0} {1:00}:{2:00}", icon, seconds / 60, seconds % 60);
        }

        internal static string FormatWorldTime(float worldDayFraction)
        {
            float elapsedSinceDawn = worldDayFraction - DawnFraction;
            if (elapsedSinceDawn < 0f)
                elapsedSinceDawn += 1f;

            return Format(elapsedSinceDawn);
        }
    }
}
