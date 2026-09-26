using System.Text.Json;
using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Repositorios;
using ApiGestionProfesoral.Servicios;
using DotNetEnv;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();

var cadenaConexion = builder.Configuration.GetConnectionString(
    "DefaultConnection");

if (string.IsNullOrWhiteSpace(cadenaConexion))
{
    throw new InvalidOperationException(
        "Falta la cadena de conexión DefaultConnection.");
}

builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy("FrontendLocal", politica =>
    {
        politica
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy("FrontendLocal", politica =>
    {
        politica
            .WithOrigins(
                "http://127.0.0.1:5500",
                "http://localhost:5500")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers()
    .AddJsonOptions(opciones =>
    {
        opciones.JsonSerializerOptions.PropertyNamingPolicy =
            JsonNamingPolicy.SnakeCaseLower;
    })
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
            {
                StatusCode = StatusCodes.Status422UnprocessableEntity
            };
        };
    });

builder.Services.AddControllers()
    .AddJsonOptions(opciones =>
    {
        opciones.JsonSerializerOptions.PropertyNamingPolicy =
            JsonNamingPolicy.SnakeCaseLower;
    })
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
            {
                StatusCode = StatusCodes.Status422UnprocessableEntity
            };
        };
    });

builder.Services.AddOpenApi();

builder.Services.AddScoped<ILineaInvestigacionRepositorio>(
    _ => new RepositorioLineaInvestigacionSqlServer(
        cadenaConexion));

builder.Services.AddScoped<
    ILineaInvestigacionServicio,
    ServicioLineaInvestigacion>();

builder.Services.AddScoped<IAreaConocimientoRepositorio>(
    _ => new RepositorioAreaConocimientoSqlServer(
        cadenaConexion));

builder.Services.AddScoped<
    IAreaConocimientoServicio,
    ServicioAreaConocimiento>();

builder.Services.AddScoped<ITerminoClaveRepositorio>(
    _ => new RepositorioTerminoClaveSqlServer(
        cadenaConexion));

builder.Services.AddScoped<
    ITerminoClaveServicio,
    ServicioTerminoClave>();

builder.Services.AddScoped<IProgramaRepositorio>(
    _ => new RepositorioProgramaSqlServer(
        cadenaConexion));

builder.Services.AddScoped<
    IProgramaServicio,
    ServicioPrograma>();

builder.Services.AddScoped<IRedRepositorio>(
    _ => new RepositorioRedSqlServer(
        cadenaConexion));

builder.Services.AddScoped<
    IRedServicio,
    ServicioRed>();

var app = builder.Build();

app.UseExceptionHandler(configuracion =>
{
    configuracion.Run(async contexto =>
    {
        var excepcion = contexto.Features
            .Get<IExceptionHandlerFeature>()?
            .Error;

        if (excepcion is NoEncontradoExcepcion)
        {
            contexto.Response.StatusCode =
                StatusCodes.Status404NotFound;
                contexto.Response.ContentType = "application/json";

            await contexto.Response.WriteAsJsonAsync(new
            {
                estado = 404,
                mensaje = excepcion.Message
            });

            return;
        }

        if (excepcion is ArgumentException)
        {
            contexto.Response.StatusCode =
                StatusCodes.Status400BadRequest;
                contexto.Response.ContentType = "application/json";

            await contexto.Response.WriteAsJsonAsync(new
            {
                estado = 400,
                mensaje = excepcion.Message
            });

            return;
        }

        contexto.Response.StatusCode =
            StatusCodes.Status500InternalServerError;
            contexto.Response.ContentType = "application/json";

        await contexto.Response.WriteAsJsonAsync(new
        {
            estado = 500,
            mensaje = "Ocurrió un error interno."
        });
    });
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => Results.Json(new
{
    mensaje = "API Gestión Profesoral funcionando",
    version = "v1",
    contratos =
        "docs/spec_kit/versiones/v1_gestion_profesoral/6_contracts.md"
}));

app.UseCors("FrontendLocal");

app.MapControllers();

app.Run();