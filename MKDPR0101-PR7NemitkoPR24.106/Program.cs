using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MKDPR0101_PR7NemitkoPR24._106
{
    public class DateHelper
    {
        // == Задание 1: Модификаторы доступа ==
        public string GetCurrentDate()
        {
            return FormatDate(DateTime.Now);
        }
        private string FormatDate(DateTime date)
        {
            return date.ToString("dd.MM.yyyy");
        }
        protected DateTime AddDaysToDate(DateTime date, int days)
        {
            return date.AddDays(days);
        }
        internal int CompareDates(DateTime date1, DateTime date2)
        {
            return DateTime.Compare(date1, date2);
        }

        // == Задание 2: Статические методы и параметры ==
        public static bool IsLeapYear(int year)
        {
            if (!IsYearValid(year))
                throw new ArgumentOutOfRangeException(nameof(year), "Год должен быть положительным.");
            return (year % 4 == 0) && (year % 100 != 0 || year % 400 == 0);
        }
        private static bool IsYearValid(int year)
        {
            return year > 0;
        }
        public int CalculateAge(DateTime birthDate)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age))
                age--;
            return age;
        }
        public string FormatDateWithSeparator(DateTime date, string separator = "-")
        {
            return date.ToString($"yyyy{separator}MM{separator}dd");
        }

        // == Задание 3: ref и out параметры ==
        public void AddDaysRef(ref DateTime date, int days)
        {
            date = date.AddDays(days);
        }
        public bool TryParseDate(string input, out DateTime result)
        {
            return DateTime.TryParse(input, out result);
        }
        public void GetDateComponents(DateTime date, out int day, out int month, out int year)
        {
            day = date.Day;
            month = date.Month;
            year = date.Year;
        }

        // == Задание 4: Перегрузка методов ==
        public DateTime AddDate(DateTime date, int days)
        {
            return date.AddDays(days);
        }
        public DateTime AddDate(DateTime date, int years, int months, int days)
        {
            date = date.AddYears(years);
            date = date.AddMonths(months);
            date = date.AddDays(days);
            return date;
        }
        public DateTime AddDate(string dateString, int days)
        {
            if (DateTime.TryParse(dateString, out DateTime date))
                return date.AddDays(days);
            throw new ArgumentException("Неверный формат даты", nameof(dateString));
        }
        public DateTime AddDate(DateTime date, TimeSpan interval)
        {
            return date.Add(interval);
        }

        // == Задание 5: Рекурсия ==
        public int CountLeapYearsRecursive(int startYear, int endYear)
        {
            if (startYear > endYear)
                return 0;
            return (IsLeapYear(startYear) ? 1 : 0) + CountLeapYearsRecursive(startYear + 1, endYear);
        }
        public DateTime FindNextFriday13th(DateTime startDate)
        {
            if (startDate.Day == 13 && startDate.DayOfWeek == DayOfWeek.Friday)
                return startDate;
            if (startDate > startDate.AddYears(400))
                throw new InvalidOperationException("Пятница 13-ое не найдена в ближайших 400 годах.");

            return FindNextFriday13th(startDate.AddDays(1));
        }
    }
    public class ExtendedDateHelper : DateHelper
    {
        public DateTime GetTomorrowDate()
        {
            return AddDaysToDate(DateTime.Today, 1);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            DateHelper helper = new DateHelper();
            ExtendedDateHelper extHelper = new ExtendedDateHelper();

            Console.WriteLine("== Задание 1: Модификаторы доступа ==");

            Console.WriteLine($"GetCurrentDate(): {helper.GetCurrentDate()}");

            Console.WriteLine($"CompareDates(now, yesterday): {helper.CompareDates(DateTime.Now, DateTime.Now.AddDays(-1))}");

            Console.WriteLine($"GetTomorrowDate() через protected: {extHelper.GetTomorrowDate():dd.MM.yyyy}");

            Console.WriteLine("\n== Задание 2: Статика и параметры ==");

            Console.WriteLine($"IsLeapYear(2024): {DateHelper.IsLeapYear(2024)}");

            DateTime birth = new DateTime(1990, 5, 15);
            Console.WriteLine($"CalculateAge(15.05.1990): {helper.CalculateAge(birth)} лет");

            Console.WriteLine($"FormatDateWithSeparator(now): {helper.FormatDateWithSeparator(DateTime.Now)}");
            Console.WriteLine($"FormatDateWithSeparator(now, '.'): {helper.FormatDateWithSeparator(DateTime.Now, ".")}");

            Console.WriteLine("\n== Задание 3: ref и out ==");
            
            DateTime dateForRef = DateTime.Today;
            Console.WriteLine($"До AddDaysRef: {dateForRef:dd.MM.yyyy}");
            helper.AddDaysRef(ref dateForRef, 7);
            Console.WriteLine($"После AddDaysRef +7 дней: {dateForRef:dd.MM.yyyy}");
            
            string dateStr = "2025-12-31";
            if (helper.TryParseDate(dateStr, out DateTime parsed))
                Console.WriteLine($"TryParseDate('{dateStr}') успешно: {parsed:dd.MM.yyyy}");
            
            DateTime someDate = new DateTime(2023, 10, 5);
            helper.GetDateComponents(someDate, out int day, out int month, out int year);
            Console.WriteLine($"GetDateComponents({someDate:dd.MM.yyyy}) => день={day}, месяц={month}, год={year}");

            Console.WriteLine("\n== Задание 4: Перегрузка AddDate ==");
            DateTime baseDate = new DateTime(2023, 1, 15);
            Console.WriteLine($"Исходная дата: {baseDate:dd.MM.yyyy}");
            Console.WriteLine($"AddDate(baseDate, 10): {helper.AddDate(baseDate, 10):dd.MM.yyyy}");
            Console.WriteLine($"AddDate(baseDate, 1, 2, 5): {helper.AddDate(baseDate, 1, 2, 5):dd.MM.yyyy}");
            Console.WriteLine($"AddDate('2023-12-31', 5): {helper.AddDate("2023-12-31", 5):dd.MM.yyyy}");
            Console.WriteLine($"AddDate(baseDate, TimeSpan.FromDays(30)): {helper.AddDate(baseDate, TimeSpan.FromDays(30)):dd.MM.yyyy}");

            Console.WriteLine("\n== Задание 5: Рекурсия ==");
            int start = 2000, end = 2020;
            Console.WriteLine($"Количество високосных лет с {start} по {end}: {helper.CountLeapYearsRecursive(start, end)}");
            DateTime today = DateTime.Today;
            DateTime nextFriday13 = helper.FindNextFriday13th(today);
            Console.WriteLine($"Ближайшая пятница 13-го после {today:dd.MM.yyyy}: {nextFriday13:dd.MM.yyyy} (день недели: {nextFriday13:dddd})");
        }
    }
}
