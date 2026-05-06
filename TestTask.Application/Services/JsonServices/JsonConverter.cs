using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Text.RegularExpressions;
using TestTask.Application.Extentions;
using TestTask.Application.Interfaces;
using TestTask.Application.Services.JsonServices.Models;
using TestTask.Domain.Models;

using DomainCity = TestTask.Domain.Models.City;
using DomainPhone = TestTask.Domain.Models.Phone;
using JsonCity = TestTask.Application.Services.JsonServices.Models.City;
using JsonPhone = TestTask.Application.Services.JsonServices.Models.Phone;

namespace TestTask.Application.Services.JsonServices;

internal class JsonConverter(ILogger<JsonConverter> logger) : IJsonConverter
{
    public List<Office> Convert(List<JsonCity> cities, CancellationToken cancellationToken)
    {
        logger.LogInformation("Начало конвертации JSON представлени в доменную модель");

        // Запускаем параллельную обработку для увеличения скорости работы.
        var result = cities
            .AsParallel()
            .WithCancellation(cancellationToken)
            .WithDegreeOfParallelism(Environment.ProcessorCount)
            .SelectMany(ConvertCity)
            .ToList();

        logger.LogInformation("Конвертация завершена. Количество полученных офисов: {count}", result.Count);

        return result;
    }

    /// <summary>
    /// Основной конвертер.
    /// </summary>
    /// <param name="city">Город с терминалами.</param>
    /// <returns>Список офисов.</returns>
    private List<Office> ConvertCity(JsonCity city)
    {
        logger.LogInformation("Конвертация для города {city}", city.Name);
        var domainCity = new DomainCity
        {
            Id = int.Parse(city.Id),
            Name = city.Name,
        };

        var offices = new List<Office>(city.Terminals.Terminal.Count);
        foreach (var terminal in city.Terminals.Terminal)
        {
            var office = new Office
            {
                Id = int.Parse(terminal.Id),
                City = domainCity,
                CityCode = city.CityId,
                CityId = domainCity.Id,
                Type = ConvertOfficeType(terminal),
                CountryCode = ConvertCountryCode(terminal),
                Coordinates = new Coordinates
                {
                    Latitude = double.TryParse(terminal.Latitude, CultureInfo.InvariantCulture, out var latitude) ? latitude : 0,
                    Longitude = double.TryParse(terminal.Longitude, CultureInfo.InvariantCulture, out var longitude) ? longitude : 0,
                },
                WorkTime = ConvertWorktime(terminal.WorkTables.Worktables),
                Phones = ConvertPhones(terminal.Phones)
            };

            var address = ConvertAddress(city.Name, terminal);
            office.AddressRegion = address.Region;
            office.AddressCity = address.City;
            office.AddressStreet = address.Street;
            office.AddressHouseNumber = address.HouseNumber;
            office.AddressApartment = address.Appartment;

            offices.Add(office);
        }

        return offices;
    }

    /// <summary>
    /// Конвертация типов офисов.
    /// </summary>
    /// <param name="terminal">Терминалы.</param>
    /// <returns>Тип офиса.</returns>
    private static OfficeType? ConvertOfficeType(Terminal terminal)
    {
        if (terminal.IsPvz)
            return OfficeType.PVZ;

        if (terminal.IsOffice)
            return OfficeType.POSTAMAT;

        if (terminal.IsStorage)
            return OfficeType.WAREHOUSE;

        return null;
    }

    /// <summary>
    /// Поиск кода страны через номер телефона. В модели JSON этого поля нет.
    /// </summary>
    /// <param name="terminal">Терминал.</param>
    /// <returns>Код страны, если указан номер телефона.</returns>
    private static string ConvertCountryCode(Terminal terminal)
    {
        var phone = terminal.Phones.FirstOrDefault()?.Number;
        if (phone is null)
            return string.Empty;

        var code = phone.Split(' ')
            .First();

        return code;
    }

    /// <summary>
    /// Конвертер времени работы офиса.
    /// </summary>
    /// <param name="workTable">Таблица времени работы.</param>
    /// <returns>Строковое представление.</returns>
    private static string ConvertWorktime(List<WorkTable> workTable)
    {
        var result = string.Empty;
        foreach (var worktime in workTable)
        {
            result += $"{worktime.Department}: {worktime.TimeTable}{Environment.NewLine}";
        }

        return result;
    }

    /// <summary>
    /// Конвертация номера телефона.
    /// </summary>
    /// <param name="jsonPhones">JSON модель номера телефона.</param>
    /// <returns>Список телефонных номеров.</returns>
    private static List<DomainPhone> ConvertPhones(List<JsonPhone> jsonPhones)
    {
        var phones = new List<DomainPhone>(jsonPhones.Count);
        foreach (var jsonPhone in jsonPhones)
        {
            var phone = new DomainPhone
            {
                PhoneNumber = jsonPhone.Number,
                Additional = $"{jsonPhone.Type}. {jsonPhone.Comment}"
            };

            phones.Add(phone);
        }

        return phones;
    }

    /// <summary>
    /// Конвертер адреса.
    /// </summary>
    /// <param name="city">Город.</param>
    /// <param name="terminal">Терминал.</param>
    /// <returns>Адрес.</returns>
    /// <remarks>В идеале пользоваться API ДаДата. Парсер упрощен.</remarks>
    private static Address ConvertAddress(string city, Terminal terminal)
    {
        var address = new Address();
        address.City = city;

        var fullAddressSplit = terminal.FullAddress.Split(',').Trim();
        var startIndex = Regex.IsMatch(fullAddressSplit[0], @"\d+") ? 1 : 0;
        var isFederalCenter = Regex.IsMatch(fullAddressSplit[startIndex], @$"\<{city}\>");
        address.Region = isFederalCenter
            ? null
            : fullAddressSplit[startIndex];

        if (isFederalCenter)
            startIndex--;

        var len = fullAddressSplit.Length;
        address.Street = len > startIndex + 2 ? fullAddressSplit[startIndex + 2] : null;
        address.HouseNumber = len > startIndex + 3 ? fullAddressSplit[startIndex + 3] : null;
        address.Appartment = len > startIndex + 4 ? fullAddressSplit[startIndex + 4] : null;

        return address;
    }

    /// <summary>
    /// Локальный класс для удобства конвертации адреса.
    /// </summary>
    private class Address
    {
        public string? Region { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? HouseNumber { get; set; }
        public string? Appartment { get; set; }
    }
}
