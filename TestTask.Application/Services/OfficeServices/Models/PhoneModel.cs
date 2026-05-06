using TestTask.Domain.Models;

namespace TestTask.Application.Services.OfficeServices.Models;

public record PhoneModel
{
    public PhoneModel(Phone phone)
    {
        Id = phone.Id;
        OfficeId = phone.OfficeId;
        PhoneNumber = phone.PhoneNumber;
        Additional = phone.Additional;
    }

    public int Id { get; init; }
    public int OfficeId { get; init; }
    public string PhoneNumber { get; init; }
    public string? Additional { get; init; }
}
