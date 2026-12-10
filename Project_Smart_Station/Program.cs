using Microsoft.EntityFrameworkCore;
using Smart_Station_REST.Data;
using Smart_Station_REST.Models;
using Smart_Station_REST.Repositories;
using Smart_Station_REST.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IRepository<Journey>, JourneyRepository>();
builder.Services.AddTransient<IConsumeRESTService<WeatherAPIResponse>, WeatherForecastService>();
builder.Services.AddTransient<IConsumeRESTService<CoordsAPIResponse>, CityCoordinateService>();

builder.Services.AddHttpClient();

//builder.Services.AddSingleton<IRepository<Journey>, JourneyRepository>();
builder.Services.AddScoped<IRepository<Journey>, JourneyDbRepo>();

builder.Services.AddDbContext<SmartStationDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("SmartStationDbContext")
    ?? throw new InvalidOperationException("Connection string 'SmartStationDbContext' not found.");
    options.UseSqlServer(connectionString);
}
    );
    

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });

}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
