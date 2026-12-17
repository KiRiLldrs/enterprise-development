using Bogus;
using HotelSystem.Application.Contracts.Bookings;
using HotelSystem.Application.Contracts.Clients;
using HotelSystem.Application.Contracts.Rooms;
using HotelSystem.Application.Contracts.RoomTypes;
using HotelSystem.Domain.Shared.Enums;

namespace HotelSystem.Generator.Nats;

/// <summary>
/// Генератор тестовых данных для гостиницы
/// </summary>
public class HotelDataGenerator
{
    private readonly Faker _faker = new("ru");

    /// <summary>
    /// Генерирует типы номеров для гостиницы
    /// </summary>
    public List<RoomTypeRequest> GenerateRoomTypes()
    {
        return Enum.GetValues<RoomCategory>()
            .Select(category => new RoomTypeRequest
            {
                Category = category,
                Area = _faker.Random.Double(18, 60),
                BedCount = _faker.Random.Int(1, 4),
                HasBathOrShower = _faker.Random.Bool(),
                PricePerDay = _faker.Random.Int(1500, 15000)
            })
            .ToList();
    }

    /// <summary>
    /// Генерирует тестовых клиентов
    /// </summary>
    public List<ClientRequest> GenerateClients()
    {
        return Enumerable.Range(0, 20)
            .Select(_ => new ClientRequest
            {
                PassportNumber = _faker.Random.Replace("##########"),
                LastName = _faker.Name.LastName(),
                FirstName = _faker.Name.FirstName(),
                Patronymic = _faker.Name.FirstName(),
                BirthDate = _faker.Date.Between(
                    new DateTime(1950, 1, 1),
                    new DateTime(2005, 12, 31)),
                Citizenship = "Российская Федерация"
            })
            .ToList();
    }

    /// <summary>
    /// Генерирует номера гостиницы с использованием идентификаторов типов номеров
    /// </summary>
    public List<RoomRequest> GenerateRooms(IReadOnlyList<int> roomTypeIds)
    {
        return Enumerable.Range(0, 30)
            .Select(i =>
            {
                var floor = i / 10 + 1;

                return new RoomRequest
                {
                    RoomNumber = floor * 100 + (i % 10),
                    Floor = floor,
                    HasBalcony = _faker.Random.Bool(),
                    RoomTypeId = _faker.Random.ArrayElement(roomTypeIds.ToArray())
                };
            })
            .ToList();
    }

    /// <summary>
    /// Генерирует бронирования с использованием идентификаторов клиентов и номеров
    /// </summary>
    public List<BookingRequest> GenerateBookings(
        IReadOnlyList<int> clientIds,
        IReadOnlyList<int> roomIds)
    {
        return Enumerable.Range(0, 40)
            .Select(_ => new BookingRequest
            {
                ClientId = _faker.Random.ArrayElement(clientIds.ToArray()),
                RoomId = _faker.Random.ArrayElement(roomIds.ToArray()),
                CheckInDate = _faker.Date.Between(
                    DateTime.Today,
                    DateTime.Today.AddDays(180)),
                NumberOfDays = _faker.Random.Int(1, 14)
            })
            .ToList();
    }
}