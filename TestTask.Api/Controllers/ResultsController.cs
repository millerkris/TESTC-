using Microsoft.AspNetCore.Mvc;
using TestTask.Application.DTOs;
using TestTask.Application.Interfaces;

namespace TestTask.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResultsController : ControllerBase
{
    private readonly IResultService _resultService;

    public ResultsController(IResultService resultService)
    {
        _resultService = resultService;
    }

    [HttpGet]
    public async Task<IActionResult> GetFilteredResults([FromQuery] ResultFilterDto filter)
    {
        var results = await _resultService.GetFilteredResultsAsync(filter);
        return Ok(results);
    }
}