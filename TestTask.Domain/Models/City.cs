namespace TestTask.Domain.Models;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; }

    public virtual List<Office> Offices { get; set; }
}
