using System;

namespace HousingAuthorization.Services
{
    internal static class WorkSchedule
    {
        private static readonly TimeSpan Start = new TimeSpan(10, 0, 0);
        public static readonly TimeSpan End = new TimeSpan(19, 0, 0);

        public static bool IsWorkingTime(TimeSpan time)
        {
            // В 19:00:00 вход ещё разрешён.
            return time >= Start && time < End.Add(TimeSpan.FromSeconds(1));
        }

        public static string GetGreeting(TimeSpan time)
        {
            if (time < new TimeSpan(12, 1, 0))
                return "Доброе утро";
            if (time < new TimeSpan(17, 1, 0))
                return "Добрый день";
            return "Добрый вечер";
        }
    }
}
