namespace HotelSystem.Application.Contracts.Generator;

/// <summary>
/// Результат обработки запроса генератора сервером
/// </summary>
public class GeneratorResponse
{
    /// <summary>
    /// Показывает, успешно ли обработан запрос
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Идентификатор созданной записи
    /// </summary>
    public int? Id { get; set; }

    /// <summary>
    /// Описание ошибки при неудачной обработке
    /// </summary>
    public string? Error { get; set; }
}