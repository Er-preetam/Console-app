using System.Globalization;

namespace TaskTracker.UI;

/// <summary>
/// Reads and validates user input. Every method keeps asking until the
/// input is valid, so bad input never crashes the program.
/// </summary>
public static class InputHelper
{
    public const string DateFormat = "yyyy-MM-dd";

    /// <summary>Reads a line. Throws if the input stream has ended (e.g. Ctrl+Z / Ctrl+D).</summary>
    public static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        string? line = Console.ReadLine();
        if (line == null)
            throw new EndOfStreamException("Input ended.");
        return line.Trim();
    }

    public static string ReadRequired(string prompt)
    {
        while (true)
        {
            string value = ReadLine(prompt);
            if (value.Length > 0)
                return value;
            ShowError("This field cannot be empty.");
        }
    }

    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            string text = ReadLine(prompt);
            int value = int.Parse(text);
            if (value >= min && value <= max)
                return value;
            ShowError($"Please enter a whole number from {min} to {max}.");
        }
    }

    /// <summary>Reads a date in yyyy-MM-dd format. If allowBlank is true, Enter returns null.</summary>
    public static DateTime? ReadDate(string prompt, bool allowBlank = false)
    {
        while (true)
        {
            string text = ReadLine(prompt);
            if (allowBlank && text.Length == 0)
                return null;
            if (DateTime.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                return date;
            ShowError($"Please enter a valid date in the format {DateFormat} (for example 2026-12-31).");
        }
    }

    /// <summary>Shows the values of an enum as a numbered list and returns the chosen one.</summary>
    public static T ReadEnum<T>(string title, bool allowBlank = false) where T : struct, Enum
    {
        T[] values = Enum.GetValues<T>();
        Console.WriteLine(title);
        for (int i = 0; i < values.Length; i++)
            Console.WriteLine($"  {i + 1}. {values[i]}");

        while (true)
        {
            string text = ReadLine(allowBlank ? "Choose (Enter to keep): " : "Choose: ");
            if (allowBlank && text.Length == 0)
                return default;
            if (int.TryParse(text, out int n) && n >= 1 && n <= values.Length)
                return values[n - 1];
            ShowError($"Please enter a number from 1 to {values.Length}.");
        }
    }

    public static bool Confirm(string prompt)
    {
        string answer = ReadLine(prompt + " (y/n): ");
        return answer.Equals("y", StringComparison.OrdinalIgnoreCase) ||
               answer.Equals("yes", StringComparison.OrdinalIgnoreCase);
    }

    public static void ShowError(string message)
    {
        ConsoleColor old = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("  ! " + message);
        Console.ForegroundColor = old;
    }

    public static void ShowSuccess(string message)
    {
        ConsoleColor old = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("  " + message);
        Console.ForegroundColor = old;
    }
}
