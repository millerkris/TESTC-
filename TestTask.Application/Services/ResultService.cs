using Microsoft.EntityFrameworkCore;
using TestTask.Application.DTOs;
using TestTask.Application.Interfaces;

namespace TestTask.Application.Services;

public class ResultService : IResultService
{
    private readonly IAppDbContext _context;

    public ResultService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ResultResponseDto>> GetFilteredResultsAsync(ResultFilterDto filter)
    {
        var query = _context.Results.AsQueryable();

        if (!string.IsNullOrEmpty(filter.FileName))
            query = query.Where(r => r.FileName.Contains(filter.FileName));

        if (filter.MinDateFrom.HasValue)
            query = query.Where(r => r.MinDate >= filter.MinDateFrom.Value);
        if (filter.MinDateTo.HasValue)
            query = query.Where(r => r.MinDate <= filter.MinDateTo.Value);

        if (filter.AvgValueFrom.HasValue)
            query = query.Where(r => r.AvgValue >= filter.AvgValueFrom.Value);
        if (filter.AvgValueTo.HasValue)
            query = query.Where(r => r.AvgValue <= filter.AvgValueTo.Value);

        if (filter.AvgExecTimeFrom.HasValue)
            query = query.Where(r => r.AvgExecutionTime >= filter.AvgExecTimeFrom.Value);
        if (filter.AvgExecTimeTo.HasValue)
            query = query.Where(r => r.AvgExecutionTime <= filter.AvgExecTimeTo.Value);

        var results = await query.ToListAsync();

        return results.Select(r => new ResultResponseDto
        {
            Id = r.Id,
            FileName = r.FileName,
            DeltaSeconds = r.DeltaSeconds,
            MinDate = r.MinDate,
            AvgExecutionTime = r.AvgExecutionTime,
            AvgValue = r.AvgValue,
            MedianValue = r.MedianValue,
            MaxValue = r.MaxValue,
            MinValue = r.MinValue
        }).ToList();
    }
}