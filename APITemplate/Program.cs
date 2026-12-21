using Microsoft.EntityFrameworkCore;
using APITemplate.Context;
using APITemplate.Interface;
using APITemplate.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddHttpClient<IUserService, UserService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["DummyJson:BaseUrl"]!);
});

builder.Services.AddHttpClient<IOpenWeatherService, OpenWeatherService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["OpenWeather:BaseUrl"]!);
});

builder.Services.AddScoped<IWeatherService, WeatherService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
