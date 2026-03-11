using API_Hexagonal_Almoxarifado.Data.Context;
using API_Hexagonal_Almoxarifado.Interfaces.IRepositories;
using API_Hexagonal_Almoxarifado.Interfaces.IServices;
using API_Hexagonal_Almoxarifado.Repositories;
using API_Hexagonal_Almoxarifado.Services;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IProdutoServices, ProdutoServices>();
builder.Services.AddScoped<IProdutoRepositories, ProdutoRepositories>();

var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<DataContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)
    ));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "Almoxarifado Hospital")
    );
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
