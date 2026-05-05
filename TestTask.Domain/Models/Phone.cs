namespace TestTask.Domain.Models;

/// <summary>
/// Номер телефона.
/// </summary>
public class Phone
{
    /// <summary>
    /// Идентификатор.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор офиса.
    /// </summary>
    public int OfficeId { get; set; }

    /// <summary>
    /// Номер телефона.
    /// </summary>
    public string PhoneNumber { get; set; } = null!;

    /// <summary>
    /// Дополнительная информация.
    /// </summary>
    public string? Additional { get; set; }

    /// <summary>
    /// Офис.
    /// </summary>
    public Office Office { get; set; }
}
