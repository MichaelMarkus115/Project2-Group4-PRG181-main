namespace LibrarySystem.Helpers
{
    /// <summary>
    /// Provides safe, validated console I/O methods.
    /// </summary>
    public static class ConsoleHelper
    {
        /// <summary>
        /// Reads a non-empty string from the console.
        /// Re-prompts until valid input is received.
        /// </summary>
        public static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                PrintWarning("Input cannot be empty. Please try again.");
            }
        }

        /// <summary>
        /// Reads a positive integer from the console.
        /// Re-prompts on invalid input.
        /// </summary>
        public static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? raw = Console.ReadLine()?.Trim();

                if (int.TryParse(raw, out int value) && value > 0)
                    return value;

                PrintWarning("Invalid input. Please enter a valid positive number.");
            }
        }

        /// <summary>
        /// Reads a menu choice integer (1–max). Re-prompts on invalid input.
        /// </summary>
        public static int ReadMenuChoice(int max)
        {
            while (true)
            {
                Console.Write("  Enter your choice: ");
                string? raw = Console.ReadLine()?.Trim();

                if (int.TryParse(raw, out int choice) && choice >= 1 && choice <= max)
                    return choice;

                PrintWarning($"Please enter a number between 1 and {max}.");
            }
        }

        // ─── Coloured Output Helpers ──────────────────────────────

        public static void PrintSuccess(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  {msg}");
            Console.ResetColor();
        }

        public static void PrintError(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  {msg}");
            Console.ResetColor();
        }

        public static void PrintWarning(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  ⚠  {msg}");
            Console.ResetColor();
        }

        public static void PrintInfo(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(msg);
            Console.ResetColor();
        }

        public static void PrintDivider(char c = '─', int width = 65)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string(c, width));
            Console.ResetColor();
        }

        /// <summary>Pauses execution until the user presses any key.</summary>
        public static void PauseForUser()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\n  Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey(intercept: true);
        }
    }
}
