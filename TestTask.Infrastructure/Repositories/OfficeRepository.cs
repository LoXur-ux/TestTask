using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TestTask.Domain.Interfaces;
using TestTask.Domain.Models;

namespace TestTask.Infrastructure.Repositories;

internal class OfficeRepository(
    ITestTaskDbContext dbContext,
    ILogger<OfficeRepository> logger)
    : IOfficeRepository
{
    /// <inheritdoc/>
    public async Task AddOffices(List<Office> offices, CancellationToken cancellationToken)
    {
        await dbContext.Offices.AddRangeAsync(offices, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task ClearDatabase(CancellationToken cancellationToken)
    {
        // Работает через удаление/создание занаво БД
        await dbContext.Database.EnsureDeletedAsync(cancellationToken);
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<int> FindCityIdByName(string city, string? region, CancellationToken cancellationToken)
    {
        logger.LogInformation("Начат поиск идентификатора города по его номеру: city={city}, region={region}", city, region);
        try
        {
            var query = dbContext.Offices.AsNoTracking();
            query = region is null
                ? query.Where(x => x.AddressCity == city)
                : query.Where(x => x.AddressRegion == region && x.AddressCity == city);

            var cityId = await query.Select(x => x.CityId)
                .FirstOrDefaultAsync(cancellationToken);

            logger.LogInformation("Город найден с идентификатором: {id}", cityId);

            return cityId;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Произошла ошибка при поиске идентификатора города по его названию: city={city}, region={region}", city, region);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<List<Office>> FindOfficesByCity(string city, string? region, CancellationToken cancellationToken)
    {
        logger.LogInformation("Начат поиск офисов по названию города: city={city}, region={region}", city, region);
        try
        {
            var query = dbContext.Offices.AsNoTracking();
            query = region is null
                ? query.Where(x => x.AddressCity == city)
                : query.Where(x => x.AddressRegion == region && x.AddressCity == city);

            var result = await query
                .Include(x => x.Phones)
                .ToListAsync(cancellationToken);

            logger.LogInformation("Офисов по городу найдено: {count}", result.Count);

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Произошла ошибка при поиске офисов по названию: city={city}, region={region}", city, region);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<List<Office>> GetAll(CancellationToken cancellationToken)
    {
        logger.LogInformation("Начато получение всех офисов.");

        try
        {
            var query = await dbContext.Offices
                .AsNoTracking()
                .Include(x => x.Phones)
                .ToListAsync(cancellationToken);

            logger.LogInformation("Найдено {count} офисов", query.Count);

            return query;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Произошла ошибка при получении всех офисов");
            throw;
        }
    }
}
