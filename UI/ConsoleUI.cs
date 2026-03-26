namespace InventorySystem.UI
{
    public static class ConsoleUI
    {
        public static void PrintHeader(string title)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine($"║  {title,-48}║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.ResetColor();
        }

        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  ✔  {message}");
            Console.ResetColor();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ✖  ERROR: {message}");
            Console.ResetColor();
        }

        public static void PrintWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  ⚠  {message}");
            Console.ResetColor();
        }

        public static void PrintInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"     {message}");
            Console.ResetColor();
        }

        public static void PrintDivider()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  ──────────────────────────────────────────────────");
            Console.ResetColor();
        }

        public static void PressAnyKey()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey();
        }

        public static string PromptString(string label, bool required = true)
        {
            while (true)
            {
                Console.Write($"  {label}: ");
                string? input = Console.ReadLine()?.Trim();
                if (!required && string.IsNullOrWhiteSpace(input)) return "";
                if (!string.IsNullOrWhiteSpace(input)) return input;
                PrintError("This field is required.");
            }
        }

        public static int PromptInt(string label, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write($"  {label}: ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;
                PrintError($"Please enter a valid integer between {min} and {max}.");
            }
        }

        public static double PromptDouble(string label, double min = 0)
        {
            while (true)
            {
                Console.Write($"  {label}: ");
                string? input = Console.ReadLine();
                if (double.TryParse(input, out double value) && value >= min)
                    return value;
                PrintError($"Please enter a valid number (minimum: {min}).");
            }
        }

        public static bool Confirm(string message)
        {
            Console.Write($"  {message} (y/n): ");
            string? input = Console.ReadLine()?.Trim().ToLower();
            return input == "y" || input == "yes";
        }
    }
}
