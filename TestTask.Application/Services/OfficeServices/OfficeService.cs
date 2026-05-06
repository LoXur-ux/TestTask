using Microsoft.Extensions.Logging;
using TestTask.Application.Interfaces;
using TestTask.Application.Services.OfficeServices.Models;
using TestTask.Domain.Interfaces;
using TestTask.Domain.Models;

namespace TestTask.Application.Services.OfficeServices;

internal class OfficeService(
    IOfficeRepository officeRepository,
    IJsonService jsonService,
    IJsonConverter jsonConverter,
    ILogger<OfficeService> logger)
    : IOfficeService
{
    public async Task<int> FindCityIdByName(string city, string? region, CancellationToken cancellationToken)
    {
        var query = await officeRepository.FindCityIdByName(city, region, cancellationToken);

        return query;
    }

    public async Task<List<OfficeModel>> FindOfficesByCity(string city, string? region, CancellationToken cancellationToken)
    {
        try
        {
            var query = await officeRepository.FindOfficesByCity(city, region, cancellationToken);

            return query
                .Select(x => new OfficeModel(x))
                .ToList();
        }
        catch (Exception ex)
        {
            throw;
        }

    }

    public async Task<List<OfficeModel>> GetAll(CancellationToken cancellationToken)
    {
        var query = await officeRepository.GetAll(cancellationToken);

        return query
            .Select(x => new OfficeModel(x))
            .ToList();
    }

    public async Task UpdateOffices(CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Начало обновления офисов");
            var clearTask = officeRepository.ClearDatabase(cancellationToken);
            var jsonTask = jsonService.GetCities(
                Path.Combine(Path.GetDirectoryName(Environment.ProcessPath), "files/terminals.json"),
                cancellationToken);

            var json = await jsonTask;
            var offices = jsonConverter.Convert(json, cancellationToken)
                ?? throw new ArgumentNullException("Список офисов оказался null");

            await clearTask;
            await officeRepository.AddOffices(offices, cancellationToken);

            logger.LogInformation("Выполнено обновление офисов.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Произошла ошибка при выполнении обновления офисов.");
            throw;
        }
    }
}
