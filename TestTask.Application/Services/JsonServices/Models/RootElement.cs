using System.Text.Json.Serialization;

namespace TestTask.Application.Services.JsonServices.Models;

internal class RootElement
{
    [JsonPropertyName("city")]
    public List<City> Cities { get; set; }
}


