using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models
{
    public static class HelperMethods
    {
        public static List<Vacancy> MyVacancies(Guid id)
        {
            return DataBase.Vacancies.FindAll(v => v.EmployerID == id);
        }

        public static List<Vacancy> FindOnlyActiveVacancies(string? title)
        {
            return DataBase.Vacancies.FindAll(v => v.IsActive);
        }

        public static void Safe(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                try
                {
                    DataBase.AddLog($"Error: {ex.Message}");
                }
                catch { }
            }
        }

        public static void Pause()
        {
            Console.WriteLine("\nEnter to continue...");
            Console.ReadLine();
        }

        public static string Ask(string message)
        {
            Console.Write(message);
            return Console.ReadLine() ?? "";
        }

        public static string? GetNullableValue(string message)
        {
            var value = Ask(message);
            return value.Trim().Length == 0 ? null : value;
        }

        public static int AskInt(string message)
        {
            int.TryParse(Ask(message), out int number);
            return number;
        }

        public static double AskDouble(string message)
        {
            double.TryParse(Ask(message), out double number);
            return number;
        }

        public static List<string> AskList(string message)
        {
            return Ask(message).Split(',', StringSplitOptions.TrimEntries).ToList();
        }

        public static T AskEnum<T>(string title) where T : struct, Enum
        {
            var values = Enum.GetValues<T>();

            Console.WriteLine(title);

            for (int i = 0; i < values.Length; i++)
                Console.WriteLine($"{i + 1}. {values[i]}");

            while (true)
            {
                int n = AskInt("Seçim: ");

                if (n >= 1 && n <= values.Length)
                    return values[n - 1];

                Console.WriteLine("Yanlış seçim.");
            }
        }
    }
}
