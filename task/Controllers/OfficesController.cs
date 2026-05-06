using Microsoft.AspNetCore.Mvc;
using task.Models;
using TestTask.Application.Interfaces;

namespace task.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OfficesController(IOfficeService officeService) : ControllerBase
{
    [HttpGet("search/byCity")]
    public async Task<IActionResult> FindOfficesByCityName(string city, string? region, CancellationToken cancellationToken)
    {
        try
        {
            var response = await officeService.FindOfficesByCity(city, region, cancellationToken);

            return Ok(new ResponseModel(response));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            var response = await officeService.GetAll(cancellationToken);

            return Ok(new ResponseModel(response));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
