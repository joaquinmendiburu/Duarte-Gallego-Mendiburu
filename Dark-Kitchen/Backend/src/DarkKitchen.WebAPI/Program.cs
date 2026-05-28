using DarkKitchen.ServerFactory;
using DarkKitchen.WebAPI.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddWebApiServices(builder.Configuration);

if(builder.Environment.IsDevelopment())
{
    builder.Services.AddCors(options =>
        options.AddDefaultPolicy(policy =>
        {
            policy.WithOrigins("http://localhost:4200", "http://127.0.0.1:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
        }));
}

var app = builder.Build();

await app.Services.InitializeDatabaseAsync();

app.ConfigureWebApplication();

app.Run();
