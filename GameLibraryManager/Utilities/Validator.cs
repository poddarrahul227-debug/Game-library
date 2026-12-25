using System.Text.RegularExpressions;
using GameLibraryManager.Exceptions;

namespace GameLibraryManager.Utilities;

/// <summary>Central place for all input validation rules.</summary>
public static class Validator
{
    public const int MinReleaseYear = 1950;
    public const double MaxHours = 100000;

    private static readonly Regex UsernamePattern =
        new(@"^[A-Za-z0-9_]{3,20}$", RegexOptions.Compiled);

    private static readonly Regex EmailPattern =
        new(@"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9\-]+(\.[A-Za-z0-9\-]+)*\.[A-Za-z]{2,}$", RegexOptions.Compiled);

    public static int MaxReleaseYear => DateTime.Now.Year + 5;

    public static string RequireText(string? value, string fieldName, int maxLength = 100)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException($"{fieldName} cannot be empty.");
        }

        string trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new ValidationException($"{fieldName} cannot be longer than {maxLength} characters.");
        }

        return trimmed;
    }

    public static string OptionalText(string? value, string fieldName, int maxLength = 500)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        string trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new ValidationException($"{fieldName} cannot be longer than {maxLength} characters.");
        }

        return trimmed;
    }

    public static string ValidateUsername(string? value)
    {
        string username = RequireText(value, "Username", 20);
        if (!UsernamePattern.IsMatch(username))
        {
            throw new ValidationException(
                "Username must be 3-20 characters and may contain only letters, digits and underscores.");
        }

        return username;
    }

    public static string ValidateEmail(string? value)
    {
        string email = RequireText(value, "Email address", 254);
        if (!EmailPattern.IsMatch(email))
        {
            throw new ValidationException($"'{email}' is not a valid email address.");
        }

        return email;
    }

    public static int ValidateReleaseYear(int year)
    {
        if (year < MinReleaseYear || year > MaxReleaseYear)
        {
            throw new ValidationException($"Release year must be between {MinReleaseYear} and {MaxReleaseYear}.");
        }

        return year;
    }

    public static double ValidateHours(double hours, bool mustBePositive = false)
    {
        if (double.IsNaN(hours) || double.IsInfinity(hours))
        {
            throw new ValidationException("Hours must be a valid number.");
        }

        if (hours < 0)
        {
            throw new ValidationException("Hours cannot be negative.");
        }

        if (mustBePositive && hours <= 0)
        {
            throw new ValidationException("Hours must be greater than zero.");
        }

        if (hours > MaxHours)
        {
            throw new ValidationException($"Hours cannot exceed {MaxHours:F0}.");
        }

        return hours;
    }

    public static int ValidateScore(int score)
    {
        if (score < 0)
        {
            throw new ValidationException("High score cannot be negative.");
        }

        return score;
    }

    public static DateTime ValidateNotFuture(DateTime date, string fieldName)
    {
        if (date.Date > DateTime.Today)
        {
            throw new ValidationException($"{fieldName} cannot be in the future.");
        }

        return date;
    }
}
