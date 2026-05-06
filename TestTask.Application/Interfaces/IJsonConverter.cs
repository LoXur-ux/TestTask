using TestTask.Domain.Models;
using JsonCity = TestTask.Application.Services.JsonServices.Models.City;

namespace TestTask.Application.Interfaces;

internal interface IJsonConverter
{
    public List<Office> Convert(List<JsonCity> terminals, CancellationToken cancellationToken);
}
