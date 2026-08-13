using System.Globalization;

namespace TestTask.Application.Validators;

public static class CsvValidator
{
    public static (bool IsValid, string Error) ValidateLine(string line, int lineNumber)
    {
        var parts = line.Split(';');
        if (parts.Length != 3)
            return (false, $"Line {lineNumber}: Expected 3 columns, got {parts.Length}");

        // Проверка даты
        if (!DateTime.TryParseExact(parts[0], "yyyy-MM-ddTHH-mm-ss.ffffZ", 
            CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var date))
            return (false, $"Line {lineNumber}: Invalid date format");

        if (date < new DateTime(2000, 1, 1) || date > DateTime.UtcNow)
            return (false, $"Line {lineNumber}: Date out of range (2000-01-01 to now)");

        // Проверка ExecutionTime
        if (!double.TryParse(parts[1], CultureInfo.InvariantCulture, out var execTime))
            return (false, $"Line {lineNumber}: Invalid ExecutionTime format");
        if (execTime < 0)
            return (false, $"Line {lineNumber}: ExecutionTime cannot be negative");

        // Проверка Value
        if (!double.TryParse(parts[2], CultureInfo.InvariantCulture, out var value))
            return (false, $"Line {lineNumber}: Invalid Value format");
        if (value < 0)
            return (false, $"Line {lineNumber}: Value cannot be negative");

        return (true, string.Empty);
    }
}