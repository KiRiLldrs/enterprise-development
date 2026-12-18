var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume();

var database = postgres.AddDatabase("hoteldb");

var nats = builder.AddNats("nats")
    .WithJetStream();

var server = builder.AddDotnetProject(
        "hotelsystem-server",
        "../HotelSystem.Server/HotelSystem.Server.csproj")
    .WithReference(database)
    .WithReference(nats)
    .WaitFor(database)
    .WaitFor(nats);

builder.AddDotnetProject(
        "hotelsystem-generator",
        "../HotelSystem.Generator.Nats/HotelSystem.Generator.Nats.csproj")
    .WithReference(nats)
    .WaitFor(nats)
    .WaitFor(server);

builder.AddDotnetProject(
        "hotelsystem-client",
        "../HotelSystem.Client/HotelSystem.Client.csproj")
    .WaitFor(server);

builder.Build().Run();