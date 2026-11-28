using System;

namespace Clock
{
    internal static class GameClock
    {
        private const int CycleSeconds = 30 * 60;
        private const int DaySeconds = 21 * 60;
        private const int NightSeconds = CycleSeconds - DaySeconds;
        private const int NightStartsAtSecond = 21 * 60 + 1;
        private const float DawnFraction = 0.25f;
        private const float DuskFraction = 0.75f;

        internal static string Format(float dayFraction)
        {
            int seconds = GetCycleSeconds(dayFraction);
            return string.Format("{0:00}:{1:00}", seconds / 60, seconds % 60);
        }

        internal static bool IsNight(float dayFraction)
        {
            return GetCycleSeconds(dayFraction) >= NightStartsAtSecond;
        }

        internal static string FormatWorldTime(float worldDayFraction)
        {
            return FormatSeconds(GetWorldSeconds(worldDayFraction));
        }

        internal static bool IsWorldNight(float worldDayFraction)
        {
            return worldDayFraction > DuskFraction || worldDayFraction < DawnFraction;
        }

        private static int GetCycleSeconds(float dayFraction)
        {
            return (int)Math.Floor(Math.Max(0f, Math.Min(dayFraction, 0.999999f)) * CycleSeconds);
        }

        private static string FormatSeconds(int seconds)
        {
            return string.Format("{0:00}:{1:00}", seconds / 60, seconds % 60);
        }

        private static int GetWorldSeconds(float worldDayFraction)
        {
            float fraction = Math.Max(0f, Math.Min(worldDayFraction, 0.999999f));
            if (fraction >= DawnFraction && fraction <= DuskFraction)
                return (int)Math.Floor((fraction - DawnFraction) / (DuskFraction - DawnFraction) * DaySeconds);

            float nightProgress = fraction > DuskFraction
                ? (fraction - DuskFraction) / (1f - DuskFraction + DawnFraction)
                : (fraction + 1f - DuskFraction) / (1f - DuskFraction + DawnFraction);
            return Math.Min(CycleSeconds - 1, DaySeconds + (int)Math.Floor(nightProgress * NightSeconds));
        }
    }
}
