using TestTask.Domain.Models;

namespace TestTask.Application.Services.OfficeServices.Models;

public record OfficeModel
{
    public OfficeModel(Office office)
    {
        Id = office.Id;
        Code = office.Code;
        CityCode = office.CityCode;
        Uuid = office.Uuid;
        Type = office.Type;
        CountryCode = office.CountryCode;
        Coordinates = new CoordinatesModel(office.Coordinates);
        WorkTime = office.WorkTime;
        Phones = office.Phones
            .Select(x => new PhoneModel(x))
            .ToList();
    }

    public int Id { get; init; }
    public string? Code { get; init; }
    public int? CityCode { get; init; }
    public string? Uuid { get; init; }
    public OfficeType? Type { get; init; }
    public string CountryCode { get; init; }
    public CoordinatesModel Coordinates { get; init; }
    public string? AddressRegion { get; init; }
    public string? AddressCity { get; init; }
    public string? AddressStreet { get; init; }
    public string? AddressHouseNumber { get; init; }
    public int? AddressApartment { get; init; }
    public string WorkTime { get; init; }
    public List<PhoneModel> Phones { get; init; }
}
