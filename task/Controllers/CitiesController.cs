using Microsoft.AspNetCore.Mvc;
using task.Models;
using TestTask.Application.Interfaces;

namespace task.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CitiesController(IOfficeService officeService) : ControllerBase
{
    [HttpGet("search/byId")]
    public async Task<IActionResult> FindCityId(string city, string? region, CancellationToken cancellationToken)
    {
        try
        {
            var response = await officeService.FindCityIdByName(city, region, cancellationToken);

            return Ok(new ResponseModel(response));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
