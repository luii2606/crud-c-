using CrudUsuariosAPI.Data;
using CrudUsuariosAPI.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Configurar servicios
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrar DatabaseConnection
builder.Services.AddSingleton<DatabaseConnection>();

// Registrar Repositorios (concretos, sin interfaces)
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<RolRepository>();

// Configurar CORS para permitir peticiones desde cualquier origen (útil para desarrollo)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

var app = builder.Build();

// Configurar pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();