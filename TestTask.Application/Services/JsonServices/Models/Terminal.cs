using System.Text.Json.Serialization;

namespace TestTask.Application.Services.JsonServices.Models;

public class Terminal
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("code")]
    public string Code { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("address")]
    public string Address { get; set; }

    [JsonPropertyName("fullAddress")]
    public string FullAddress { get; set; }

    [JsonPropertyName("latitude")]
    public string Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public string Longitude { get; set; }

    [JsonPropertyName("phones")]
    public List<Phone> Phones { get; set; }

    [JsonPropertyName("isPVZ")]
    public bool IsPvz { get; set; }
    [JsonPropertyName("storage")]
    public bool IsStorage { get; set; }

    [JsonPropertyName("isOffice")]
    public bool IsOffice { get; set; }

    [JsonPropertyName("worktables")]
    public WorkTables WorkTables { get; set; }
}

public class Terminals
{
    [JsonPropertyName("terminal")]
    public List<Terminal> Terminal { get; set; }
}
