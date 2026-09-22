using DotNetEnv;
using Microsoft.AspNetCore.Mvc;

Env.TraversePath().Load();

var cadenaConexion = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
if (string.IsNullOrWhiteSpace(cadenaConexion))
{
    throw new InvalidOperationException("Falta DB_CONNECTION_STRING en .env.");
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(opciones =>
    {
        opciones.InvalidModelStateResponseFactory = contexto =>
        {
            var errores = new List<string>();
            foreach (var campo in contexto.ModelState)
            {
                foreach (var error in campo.Value!.Errors)
                {
                    errores.Add(error.ErrorMessage);
                }
            }

            return new ObjectResult(new
            {
                estado = 422,
                mensaje = "Datos inválidos.",
                errores
            })
            { StatusCode = 422 };
        };
    });

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => Results.Json(new
{
    mensaje = "API Gestión Profesoral funcionando",
    version = "v1",
    contratos = "docs/spec_kit/versiones/v1_gestion_profesoral/6_contracts.md"
}));

app.MapControllers();
app.Run();
