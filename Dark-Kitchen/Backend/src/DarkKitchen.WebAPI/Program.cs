using DarkKitchen.WebAPI.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddWebApiServices(builder.Configuration);

var app = builder.Build();
app.ConfigureWebApplication();
app.Run();
