using TestTask.Application.Services.JsonServices.Models;

namespace TestTask.Application.Interfaces;

internal interface IJsonService
{
    public Task<List<City>> GetCities(string pathToJsonFile, CancellationToken cancellationToken);
}
