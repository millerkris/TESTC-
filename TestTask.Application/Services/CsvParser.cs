using System.Globalization;
using TestTask.Application.Validators;
using TestTask.Domain.Entities;

namespace TestTask.Application.Services;

public static class CsvParser
{
    public static (List<ValueRecord> Records, string Error) ParseCsv(string fileName, Stream fileStream)
    {
        var records = new List<ValueRecord>();
        using var reader = new StreamReader(fileStream);
        
        var lines = new List<string>();
        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            lines.Add(line);
        }

        // Проверка количества строк
        if (lines.Count < 1 || lines.Count > 10000)
            return (null!, $"Row count {lines.Count} is outside allowed range (1-10000)");

        // Парсим каждую строку
        for (int i = 0; i < lines.Count; i++)
        {
            var (isValid, error) = CsvValidator.ValidateLine(lines[i], i + 1);
            if (!isValid)
                return (null!, error);

            var parts = lines[i].Split(';');
            var date = DateTime.ParseExact(parts[0], "yyyy-MM-ddTHH-mm-ss.ffffZ", 
                CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal);
            date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
            var execTime = double.Parse(parts[1], CultureInfo.InvariantCulture);
            var value = double.Parse(parts[2], CultureInfo.InvariantCulture);

            records.Add(new ValueRecord
            {
                Id = Guid.NewGuid(),
                FileName = fileName,
                Date = date,
                ExecutionTime = execTime,
                Value = value
            });
        }

        return (records, string.Empty);
    }
}