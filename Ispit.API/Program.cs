using Ispit.API.DbContext;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
//dodajemo swagger generator
builder.Services.AddSwaggerGen();

//konfiguracija baze
var connectionString = builder.Configuration.GetConnectionString("IspitDbConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString)
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger(); //openApi specifikacija u json formatu
    app.UseSwaggerUI(); //Vizualna reprezentacija swagera
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
