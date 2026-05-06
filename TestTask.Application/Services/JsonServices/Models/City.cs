using System.Text.Json.Serialization;

namespace TestTask.Application.Services.JsonServices.Models;

internal class City
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("cityID")]
    public int? CityId { get; set; }

    [JsonPropertyName("terminals")]
    public Terminals Terminals { get; set; }
}
