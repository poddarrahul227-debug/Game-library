using System.Globalization;

namespace GameLibraryManager.UI;

/// <summary>Safe console input/output helpers. Invalid input is re-prompted, never crashes the app.</summary>
public static class ConsoleHelper
{
    /// <summary>Reads one trimmed line. Throws EndOfStreamException if the input stream is closed.</summary>
    public static string ReadLine()
    {
        string? line = Console.ReadLine();
        if (line is null)
        {
            throw new EndOfStreamException("Console input was closed.");
        }

        return line.Trim();
    }

    public static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = ReadLine();
            if (value.Length > 0)
            {
                return value;
            }

            ShowError("This field cannot be empty.");
        }
    }

    public static string ReadOptional(string prompt)
    {
        Console.Write(prompt);
        return ReadLine();
    }

    public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = ReadLine();

            if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result))
            {
                ShowError("Invalid input. Please enter a whole number.");
            }
            else if (result < min || result > max)
            {
                ShowError(RangeMessage(min, max));
            }
            else
            {
                return result;
            }
        }
    }

    /// <summary>Like ReadInt but an empty answer returns null (used to keep the current value).</summary>
    public static int? ReadOptionalInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = ReadLine();

            if (value.Length == 0)
            {
                return null;
            }

            if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result))
            {
                ShowError("Invalid input. Please enter a whole number or press Enter to skip.");
            }
            else if (result < min || result > max)
            {
                ShowError(RangeMessage(min, max));
            }
            else
            {
                return result;
            }
        }
    }

    public static double ReadDouble(string prompt, double min = 0)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = ReadLine();

            if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double result)
                || double.IsNaN(result) || double.IsInfinity(result))
            {
                ShowError("Invalid input. Please enter a number (for example 12.5).");
            }
            else if (result < min)
            {
                ShowError($"Value cannot be less than {min.ToString(CultureInfo.InvariantCulture)}.");
            }
            else
            {
                return result;
            }
        }
    }

    /// <summary>Reads a date in yyyy-MM-dd format. An empty answer means today. Future dates are rejected.</summary>
    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = ReadLine();

            if (value.Length == 0)
            {
                return DateTime.Today;
            }

            if (!DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                ShowError("Invalid date. Use the format yyyy-MM-dd (for example 2026-03-15).");
            }
            else if (date.Date > DateTime.Today)
            {
                ShowError("The date cannot be in the future.");
            }
            else
            {
                return date;
            }
        }
    }

    public static bool Confirm(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (y/n): ");
            string value = ReadLine().ToLowerInvariant();

            if (value is "y" or "yes")
            {
                return true;
            }

            if (value is "n" or "no")
            {
                return false;
            }

            ShowError("Please answer y or n.");
        }
    }

    public static void PrintHeader(string title)
    {
        ClearScreen();
        string line = new('=', 60);
        Console.WriteLine(line);
        Console.WriteLine($"  {title}");
        Console.WriteLine(line);
    }

    public static void ShowSuccess(string message) => WriteColored(message, ConsoleColor.Green);

    public static void ShowError(string message) => WriteColored("Error: " + message, ConsoleColor.Red);

    public static void ShowInfo(string message) => WriteColored(message, ConsoleColor.Cyan);

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press Enter to continue...");
        ReadLine();
    }

    private static void ClearScreen()
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // Output is redirected (for example to a file); clearing is not possible and not needed.
        }
    }

    private static void WriteColored(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    private static string RangeMessage(int min, int max)
    {
        if (min == int.MinValue)
        {
            return $"Please enter a number no greater than {max}.";
        }

        if (max == int.MaxValue)
        {
            return $"Please enter a number of at least {min}.";
        }

        return $"Please enter a number between {min} and {max}.";
    }
}
