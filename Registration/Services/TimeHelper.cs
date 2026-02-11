using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registration.Helpers
{
    public static class TimeHelper
    {
        /// <summary>
        /// Возвращает приветствие по времени суток (10:00-12:00 – Утро, 12:01-17:00 – День, 17:01-19:00 – Вечер)
        /// </summary>
        public static string GetGreeting()
        {
            int hour = DateTime.Now.Hour;
            int minute = DateTime.Now.Minute;

            if (hour >= 10 && hour < 12)
                return "Доброе утро";
            else if ((hour == 12 && minute >= 1) || (hour > 12 && hour < 17))
                return "Добрый день";
            else if ((hour == 17 && minute >= 1) || (hour > 17 && hour < 19))
                return "Добрый вечер";
            else
                return "Добрый ночи";
        }

        /// <summary>
        /// Проверяет, находится ли текущее время в рабочих часах (10:00–19:00)
        /// </summary>
        public static bool IsWorkTime()
        {
            var now = DateTime.Now;
            var start = new TimeSpan(10, 0, 0);
            var end = new TimeSpan(19, 0, 0);
            var currentTime = now.TimeOfDay;

            return currentTime >= start && currentTime <= end;
        }

        /// <summary>
        /// Возвращает полное приветствие с ФИО пользователя
        /// </summary>
        public static string GetFullGreeting(string lastName, string firstName, string middleName)
        {
            string greeting = GetGreeting();
            string fullName = $"{lastName} {firstName}";
            if (!string.IsNullOrWhiteSpace(middleName))
                fullName += $" {middleName}";
            
            return $"{greeting}!\n{fullName}";
        }
    }
}
