using DarkKitchen.ServerFactory;
using DarkKitchen.WebAPI.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddWebApiServices(builder.Configuration);

var app = builder.Build();

await app.Services.InitializeDatabaseAsync();

app.ConfigureWebApplication();

app.Run();
