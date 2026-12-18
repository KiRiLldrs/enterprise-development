using Aspire.NATS.Net;
using Aspire.Npgsql.EntityFrameworkCore.PostgreSQL;
using HotelSystem.Application.Services;
using HotelSystem.Domain.Models;
using HotelSystem.Domain.Repositories;
using HotelSystem.Infrastructure.EfCore.Data;
using HotelSystem.Infrastructure.EfCore.Repositories;
using HotelSystem.Infrastructure.Nats.Consumers;
using HotelSystem.Server.ExceptionHandlers;
using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using HotelSystem.Application.Contracts.Bookings;
using HotelSystem.Application.Contracts.Clients;
using HotelSystem.Application.Contracts.Rooms;
using HotelSystem.Application.Contracts.RoomTypes;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Подключение к NATS через Aspire
builder.AddNatsClient("nats");

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Client", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5192",
                "https://localhost:7134")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ReferenceNotFoundExceptionHandler>();
builder.Services.AddOpenApi();

// Подключение к PostgreSQL через Aspire
builder.AddNpgsqlDbContext<HotelDbContext>(
    "hoteldb",
    configureDbContextOptions: options =>
        options.UseHotelNamingConvention());

// Регистрация EF Core репозиториев
builder.Services.AddScoped<IRepository<Client>, EfClientRepository>();
builder.Services.AddScoped<IRepository<RoomType>, EfRoomTypeRepository>();
builder.Services.AddScoped<IRepository<Room>, EfRoomRepository>();
builder.Services.AddScoped<IBookingRepository, EfBookingRepository>();

// Регистрация сервисов приложения через интерфейсы
builder.Services.AddScoped<
    ICrudService<ClientRequest, ClientResponse>,
    ClientService>();

builder.Services.AddScoped<
    ICrudService<RoomTypeRequest, RoomTypeResponse>,
    RoomTypeService>();

builder.Services.AddScoped<
    ICrudService<RoomRequest, RoomResponse>,
    RoomService>();

builder.Services.AddScoped<IBookingService, BookingService>();

builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

// Регистрация NATS-потребителя
builder.Services.AddHostedService<NatsConsumer>();

var app = builder.Build();

// Применение миграций при запуске
if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<HotelDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.UseExceptionHandler();
app.UseCors("Client");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapDefaultEndpoints();

app.MapControllers();

app.Run();