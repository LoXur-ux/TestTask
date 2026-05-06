using System.Text.Json.Serialization;

namespace TestTask.Application.Services.JsonServices.Models;

public class WorkTable
{
    [JsonPropertyName("department")]
    public string Department { get; set; }

    [JsonPropertyName("timetable")]
    public string TimeTable { get; set; }
}

public class WorkTables
{
    [JsonPropertyName("worktable")]
    public List<WorkTable> Worktables { get; set; }
}

