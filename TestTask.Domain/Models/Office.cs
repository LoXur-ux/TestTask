namespace TestTask.Domain.Models;

/// <summary>
/// Офис (Терминал).
/// </summary>
public class Office
{
    /// <summary>
    /// Идентификатор.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Код.
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// Код города.
    /// </summary>
    public int CityCode { get; set; }

    /// <summary>
    /// Уникальный идентификатор.
    /// </summary>
    public string? Uuid { get; set; }

    /// <summary>
    /// Тип офиса.
    /// </summary>
    public OfficeType? Type { get; set; }

    /// <summary>
    /// Код страны.
    /// </summary>
    public string CountryCode { get; set; }

    /// <summary>
    /// Координаты офиса.
    /// </summary>
    public Coordinates Coordinates { get; set; }

    /// <summary>
    /// Область.
    /// </summary>
    public string? AddressRegion { get; set; }

    /// <summary>
    /// Город.
    /// </summary>
    public string? AddressCity { get; set; }

    /// <summary>
    /// Улица.
    /// </summary>
    public string? AddressStreet { get; set; }

    /// <summary>
    /// Номер здания.
    /// </summary>
    public string? AddressHouseNumber { get; set; }

    /// <summary>
    /// Помещение.
    /// </summary>
    public int? AddressApartment { get; set; }

    /// <summary>
    /// Время работы.
    /// </summary>
    public string WorkTime { get; set; }

    /// <summary>
    /// Телефоны.
    /// </summary>
    public List<Phone> Phones { get; set; }

    public Office() { }
}
