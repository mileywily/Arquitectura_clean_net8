using Microsoft.EntityFrameworkCore;
using TodoList01.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var connectionString = builder.Configuration.GetConnectionString("Connection");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

//# instala la herramienta si no la tienes
//# dotnet tool install -g dotnet-aspnet-codegenerator

//# desde la carpeta del proyecto
//#dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design

//# genera el controlador (ajusta el namespace si hace falta)
//#dotnet - aspnet-codegenerator controller -name TodoItemController -api -m TodoList01.Models.TodoItem -dc TodoList01.Context.AppDbContext -outDir Controllers -f
