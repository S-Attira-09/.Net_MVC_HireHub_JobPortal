namespace LibraryManagementSystem.UI
{
    /// <summary>Reusable helpers for coloured output and safe input.</summary>
    public static class ConsoleHelper
    {
        public static void Title(string text)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"=== {text} ===");
            Console.ResetColor();
        }

        public static void Success(string text) => Write(text, ConsoleColor.Green);
        public static void Error(string text) => Write(text, ConsoleColor.Red);
        public static void Warning(string text) => Write(text, ConsoleColor.Yellow);

        private static void Write(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        public static string ReadText(string prompt, bool required = true)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                string? input = Console.ReadLine();
                if (input == null) return string.Empty;          // end of input
                input = input.Trim().Trim('﻿');           // ignore invisible BOM characters
                if (!required || input.Length > 0) return input;
                Error("This field is required.");
            }
        }

        public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                string text = ReadText(prompt);
                if (text.Length == 0) return min;                 // end of input
                if (int.TryParse(text, out int value) && value >= min && value <= max) return value;
                Error(max == int.MaxValue ? $"Please enter a number of at least {min}." : $"Please enter a number between {min} and {max}.");
            }
        }

        /// <summary>Prints a simple aligned table.</summary>
        public static void Table(string[] headers, IEnumerable<string[]> rows)
        {
            var all = rows.ToList();
            if (all.Count == 0)
            {
                Warning("No records found.");
                return;
            }

            int[] widths = headers.Select((h, i) => Math.Max(h.Length, all.Max(r => r[i].Length))).ToArray();
            string Line(string[] cells) => string.Join(" | ", cells.Select((c, i) => c.PadRight(widths[i])));

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(Line(headers));
            Console.ResetColor();
            Console.WriteLine(string.Join("-+-", widths.Select(w => new string('-', w))));
            foreach (var r in all) Console.WriteLine(Line(r));
        }
    }
}
