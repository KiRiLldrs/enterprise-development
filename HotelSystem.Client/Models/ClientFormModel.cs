using System.ComponentModel.DataAnnotations;

namespace HotelSystem.Client.Models;

/// <summary>
/// Модель формы создания клиента
/// </summary>
public class ClientFormModel
{
    [Required]
    [StringLength(20)]
    public string PassportNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Patronymic { get; set; }

    [Required]
    public DateTime BirthDate { get; set; } = DateTime.Today;

    [Required]
    [StringLength(100)]
    public string Citizenship { get; set; } = string.Empty;
}
