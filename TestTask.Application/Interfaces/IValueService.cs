using TestTask.Application.DTOs;

namespace TestTask.Application.Interfaces;

public interface IValueService
{
    Task UploadFileAsync(string fileName, Stream fileStream);
    Task<List<ValueResponseDto>> GetLastValuesByFileNameAsync(string fileName);
}