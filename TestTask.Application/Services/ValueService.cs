using Microsoft.EntityFrameworkCore;
using TestTask.Application.DTOs;
using TestTask.Application.Interfaces;
using TestTask.Domain.Entities;

namespace TestTask.Application.Services;

public class ValueService : IValueService
{
    private readonly IAppDbContext _context;

    public ValueService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task UploadFileAsync(string fileName, Stream fileStream)
    {
        await _context.BeginTransactionAsync();

        try
        {
            var (records, error) = CsvParser.ParseCsv(fileName, fileStream);
            if (!string.IsNullOrEmpty(error))
                throw new Exception(error);

            var oldValues = await _context.Values.Where(v => v.FileName == fileName).ToListAsync();
            if (oldValues.Any())
                _context.Values.RemoveRange(oldValues);

            var oldResult = await _context.Results.FirstOrDefaultAsync(r => r.FileName == fileName);
            if (oldResult != null)
                _context.Results.Remove(oldResult);

            await _context.Values.AddRangeAsync(records);
            await _context.SaveChangesAsync();

            var result = CalculateResult(fileName, records);
            await _context.Results.AddAsync(result);
            await _context.SaveChangesAsync();

            await _context.CommitTransactionAsync();
        }
        catch
        {
            await _context.RollbackTransactionAsync();
            throw;
        }
    }

    private ResultRecord CalculateResult(string fileName, List<ValueRecord> records)
    {
        var minDate = records.Min(r => r.Date);
        var maxDate = records.Max(r => r.Date);
        var delta = (maxDate - minDate).TotalSeconds;
        var values = records.Select(r => r.Value).ToList();

        return new ResultRecord
        {
            Id = Guid.NewGuid(),
            FileName = fileName,
            DeltaSeconds = delta,
            MinDate = minDate,
            AvgExecutionTime = records.Average(r => r.ExecutionTime),
            AvgValue = values.Average(),
            MedianValue = CalculateMedian(values),
            MaxValue = values.Max(),
            MinValue = values.Min()
        };
    }

    private double CalculateMedian(List<double> values)
    {
        var sorted = values.OrderBy(v => v).ToList();
        int count = sorted.Count;
        if (count % 2 == 1)
            return sorted[count / 2];
        return (sorted[count / 2 - 1] + sorted[count / 2]) / 2.0;
    }

    public async Task<List<ValueResponseDto>> GetLastValuesByFileNameAsync(string fileName)
    {
        var values = await _context.Values
            .Where(v => v.FileName == fileName)
            .OrderByDescending(v => v.Date)
            .Take(10)
            .ToListAsync();

        return values.Select(v => new ValueResponseDto
        {
            Id = v.Id,
            FileName = v.FileName,
            Date = v.Date,
            ExecutionTime = v.ExecutionTime,
            Value = v.Value
        }).ToList();
    }
}