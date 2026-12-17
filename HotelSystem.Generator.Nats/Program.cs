using Aspire.NATS.Net;
using HotelSystem.Generator.Nats;

var builder = Host.CreateApplicationBuilder(args);

builder.AddNatsClient("nats");

builder.Services.AddSingleton<HotelDataGenerator>();
builder.Services.AddSingleton<NatsRequestSender>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();