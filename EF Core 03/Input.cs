using System.Globalization;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_03
{
    public static class Input
    {
        public const int FormWidth = 16;    // Add Customer
        public const int ShortWidth = 15;   // Open / Update / Remove

        private static void Prompt(string label, int width, string hint = "")
            => Console.Write($"{label.PadRight(width)}: {hint}");

        public static string ReadText(string label, int maxLength, int width = ShortWidth)
        {
            while (true)
            {
                Prompt(label, width);
                var value = Console.ReadLine()?.Trim() ?? "";

                if (value.Length == 0) { Error($"{label} is required."); continue; }
                if (value.Length > maxLength) { Error($"{label} must be at most {maxLength} characters."); continue; }

                return value;
            }
        }

        public static int ReadInt(string label, int width = ShortWidth)
        {
            while (true)
            {
                Prompt(label, width);
                if (int.TryParse(Console.ReadLine()?.Trim(), NumberStyles.None,
                        CultureInfo.InvariantCulture, out var number) && number > 0)
                    return number;

                Error("Please enter a valid positive number.");
            }
        }

        public static string ReadDigits(string label, int min, int max, int width = ShortWidth)
        {
            while (true)
            {
                Prompt(label, width);
                var value = Console.ReadLine()?.Trim() ?? "";

                if (Regex.IsMatch(value, "^\\d{" + min + "," + max + "}$")) return value;

                Error($"{label} must be {min} to {max} digits.");
            }
        }

        // أحرف إنجليزي وأرقام وشرطة (للـ Account Number و Branch Code)
        public static string ReadCode(string label, int maxLength, int width = ShortWidth)
        {
            while (true)
            {
                var value = ReadText(label, maxLength, width);
                if (Regex.IsMatch(value, "^[A-Za-z0-9-]+$")) return value;

                Error($"{label} may contain only letters, digits and '-'.");
            }
        }

        public static string ReadPhone(string label, int width = ShortWidth)
        {
            while (true)
            {
                Prompt(label, width);
                var value = Console.ReadLine()?.Trim() ?? "";

                if (Regex.IsMatch(value, @"^\+?\d{10,15}$")) return value;

                Error("Invalid phone number (10 to 15 digits, optional leading +).");
            }
        }

        public static string ReadEmail(string label, int maxLength, int width = ShortWidth)
        {
            while (true)
            {
                var value = ReadText(label, maxLength, width);
                if (MailAddress.TryCreate(value, out var mail) && mail.Address == value) return value;

                Error("Invalid email format.");
            }
        }

        public static DateTime ReadPastDate(string label, int width = ShortWidth)
        {
            while (true)
            {
                Prompt(label, width, "(yyyy-MM-dd) ");
                var text = Console.ReadLine()?.Trim();

                if (DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out var date)
                    && date.Date < DateTime.Today && date.Year >= 1900)
                    return date;

                Error("Invalid date. Use yyyy-MM-dd and a date in the past.");
            }
        }

        public static T ReadEnum<T>(string label) where T : struct, Enum
        {
            var values = Enum.GetValues<T>();

            while (true)
            {
                Console.WriteLine($"{label}:");
                for (int i = 0; i < values.Length; i++)
                    Console.WriteLine($"    {i + 1}) {values[i]}");

                Console.Write("    Choice: ");
                if (int.TryParse(Console.ReadLine()?.Trim(), NumberStyles.None,
                        CultureInfo.InvariantCulture, out var choice)
                    && choice >= 1 && choice <= values.Length)
                    return values[choice - 1];

                Error("Invalid choice, please try again.");
            }
        }

        public static void Success(string message) => Write(message, ConsoleColor.Green);
        public static void Error(string message) => Write(message, ConsoleColor.Red);
        public static void Info(string message) => Write(message, ConsoleColor.Cyan);

        private static void Write(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void Pause()
        {
            Console.WriteLine();
            Console.Write("Press any key to return to the menu...");
            Console.ReadKey(true);
        }
    }
}
