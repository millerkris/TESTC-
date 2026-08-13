using TestTask.Application.DTOs;

namespace TestTask.Application.Interfaces;

public interface IResultService
{
    Task<List<ResultResponseDto>> GetFilteredResultsAsync(ResultFilterDto filter);
}