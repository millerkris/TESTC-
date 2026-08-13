using Microsoft.AspNetCore.Mvc;
using TestTask.Application.DTOs;
using TestTask.Application.Interfaces;

namespace TestTask.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ValuesController : ControllerBase
{
    private readonly IValueService _valueService;

    public ValuesController(IValueService valueService)
    {
        _valueService = valueService;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadFile(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("File is empty");

        using var stream = file.OpenReadStream();
        await _valueService.UploadFileAsync(file.FileName, stream);
        return Ok("File uploaded successfully");
    }

    [HttpGet("last/{fileName}")]
    public async Task<IActionResult> GetLastValues(string fileName)
    {
        var values = await _valueService.GetLastValuesByFileNameAsync(fileName);
        return Ok(values);
    }
}