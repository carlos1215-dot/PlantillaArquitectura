using PlantillaArquitectura.Backend.API.Extensions;
using PlantillaArquitectura.Backend.CompositionRoot;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.ConfigurarSwagger();
builder.Services.AddProblemDetails();

builder.Services
    .ConfigurarBaseDeDatos(builder.Configuration)
    .ConfigurarRepositorios()
    .ConfigurarServicios()
    .ConfigurarUnitOfWork();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
}

app.UseExceptionHandler();

app.MapGet("/health", () => Results.Ok("Healthy"));

app.MapControllers();

app.Run();

public partial class Program { }

