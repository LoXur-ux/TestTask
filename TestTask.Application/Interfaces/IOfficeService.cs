using TestTask.Application.Services.OfficeServices.Models;
using TestTask.Domain.Models;

namespace TestTask.Application.Interfaces;

public interface IOfficeService
{
    Task UpdateOffices(CancellationToken cancellationToken);

    Task<List<OfficeModel>> GetAll(CancellationToken cancellationToken);
    Task<List<OfficeModel>> FindOfficesByCity(string city, string? region, CancellationToken cancellationToken);
    Task<int> FindCityIdByName(string city, string? region, CancellationToken cancellationToken);
}
