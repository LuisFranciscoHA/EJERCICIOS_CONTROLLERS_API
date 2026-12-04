using ProgramasFacpya.Api.Common;
using FluentValidation.AspNetCore;
using Scalar.AspNetCore; //----
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddFluentValidation();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<ProgramasFacpya.Api.Data.DbContext>();
builder.Services.AddScoped<ProgramasFacpya.Api.Features.Alumnos.AlumnoService>(); 
builder.Services.AddScoped<ProgramasFacpya.Api.Features.Maestros.MaestroService>(); 


//CORS PARA QUE EL FRONT SE CONECTE
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
else
{
    app.UseHttpsRedirection();
}
app.UseCors("AllowAll"); // Habilitar CORS 
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
