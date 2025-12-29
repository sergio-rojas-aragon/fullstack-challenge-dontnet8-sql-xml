
using Microsoft.EntityFrameworkCore;
using RC.Data.Contexts;
using RC.Data.Interfaces;
using RC.Data.QueryModels;
using RC.Data.Repositorys;
using Serilog;
using RC.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//base de datos
builder.Services.AddDbContext<AppDbContext>(op => 
{
    op.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// cors
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

//libreria de logs
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/api-log-.txt", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .CreateLogger();
builder.Host.UseSerilog();


// exposicion de repositorios para inyeccion de dependencias
builder.Services.AddScoped<IRegionesRepository, RegionesRepository>();
builder.Services.AddScoped<IComunasRepository, ComunasRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//cors
app.UseCors("AllowAll");

// Log de cada request
app.UseSerilogRequestLogging();

// middleware para manejo de excepciones
app.UseMiddleware<ExceptionHandleMiddleare>();

app.UseAuthorization();

app.MapControllers();

app.Run();
