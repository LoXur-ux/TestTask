using Microsoft.Extensions.Logging;
using System.Text.Json;
using TestTask.Application.Interfaces;
using TestTask.Application.Services.JsonServices.Models;

namespace TestTask.Application.Services.JsonServices;

internal class JsonService(ILogger<JsonService> logger) : IJsonService
{
    private static readonly JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = false
    };

    public async Task<List<City>> GetCities(string pathToJsonFile, CancellationToken cancellationToken)
    {
        logger.LogInformation("Получение списка городов");
        using var fileStream = new FileStream(
            pathToJsonFile,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 4096,
            useAsync: true);

        var objects = await JsonSerializer.DeserializeAsync<RootElement>(fileStream, _options, cancellationToken)
            ?? throw new InvalidOperationException("Ошибка получения данных из JSON файла");

        logger.LogInformation("Города получены ({count})", objects.Cities.Count);

        return objects.Cities;
    }
}
