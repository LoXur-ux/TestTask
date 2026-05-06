using TestTask.Domain.Models;

namespace TestTask.Application.Services.OfficeServices.Models;

public record CoordinatesModel
{
    public CoordinatesModel(Coordinates coordinates)
    {
        Latitude = coordinates.Latitude;
        Longitude = coordinates.Longitude;
    }

    public double Latitude { get; init; }
    public double Longitude { get; init; }

}
