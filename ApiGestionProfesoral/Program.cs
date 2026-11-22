using System.Text;
using System.Text.Json;
using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Repositorios;
using ApiGestionProfesoral.Servicios;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// Soporte híbrido: variables de entorno (.env local) o configuración de producción (appsettings.Production.json en MonsterASP)
var cadenaConexion = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("SqlServer")
    ?? builder.Configuration["ConnectionStrings:SqlServer"]
    ?? builder.Configuration["DB_CONNECTION_STRING"];

if (string.IsNullOrWhiteSpace(cadenaConexion))
{
    throw new InvalidOperationException(
        "Falta la cadena de conexión a la base de datos (DB_CONNECTION_STRING en .env o ConnectionStrings:SqlServer en appsettings.Production.json).");
}

var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
    ?? builder.Configuration["Jwt:Secret"]
    ?? builder.Configuration["JWT_SECRET"];

var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
    ?? builder.Configuration["Jwt:Issuer"]
    ?? builder.Configuration["JWT_ISSUER"];

var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
    ?? builder.Configuration["Jwt:Audience"]
    ?? builder.Configuration["JWT_AUDIENCE"];

if (string.IsNullOrWhiteSpace(jwtSecret) || jwtSecret.Length < 32)
{
    throw new InvalidOperationException(
        "JWT_SECRET es obligatoria y debe contener al menos 32 caracteres.");
}

if (string.IsNullOrWhiteSpace(jwtIssuer) || string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "Faltan las variables de entorno o configuración JWT_ISSUER / JWT_AUDIENCE.");
}

builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy("PermitirTodo", politica =>
    {
        politica
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddAuthentication(opciones =>
{
    opciones.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opciones.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(opciones =>
{
    opciones.RequireHttpsMetadata = false;
    opciones.SaveToken = true;
    opciones.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
    opciones.Events = new JwtBearerEvents
    {
        OnChallenge = contexto =>
        {
            contexto.HandleResponse();
            contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
            contexto.Response.ContentType = "application/json";
            return contexto.Response.WriteAsJsonAsync(new
            {
                estado = 401,
                mensaje = "Token no provisto o inválido."
            });
        },
        OnForbidden = contexto =>
        {
            contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
            contexto.Response.ContentType = "application/json";
            return contexto.Response.WriteAsJsonAsync(new
            {
                estado = 403,
                mensaje = "Acceso denegado: su rol no tiene los privilegios necesarios para ejecutar esta acción."
            });
        }
    };
});

builder.Services.AddAuthorization();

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

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Gestión Profesoral",
        Version = "v4",
        Description = "API REST del Módulo Gestión Profesoral con Autenticación JWT, RBAC y Dashboard Analítico (v4 Final)"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Autenticación JWT mediante encabezado Bearer. Ejemplo: 'Bearer {token}'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// V3 - Servicio de Autenticación y JWT (Jose)
builder.Services.AddScoped<IServicioAuth>(_ => new ServicioAuth(
    cadenaConexion,
    jwtSecret,
    jwtIssuer,
    jwtAudience));

builder.Services.AddScoped<ILineaInvestigacionRepositorio>(
    _ => new RepositorioLineaInvestigacionSqlServer(cadenaConexion));

builder.Services.AddScoped<
    ILineaInvestigacionServicio,
    ServicioLineaInvestigacion>();

builder.Services.AddScoped<IAreaConocimientoRepositorio>(
    _ => new RepositorioAreaConocimientoSqlServer(cadenaConexion));

builder.Services.AddScoped<
    IAreaConocimientoServicio,
    ServicioAreaConocimiento>();

builder.Services.AddScoped<ITerminoClaveRepositorio>(
    _ => new RepositorioTerminoClaveSqlServer(cadenaConexion));

builder.Services.AddScoped<
    ITerminoClaveServicio,
    ServicioTerminoClave>();

builder.Services.AddScoped<IProgramaRepositorio>(
    _ => new RepositorioProgramaSqlServer(cadenaConexion));

builder.Services.AddScoped<
    IProgramaServicio,
    ServicioPrograma>();

builder.Services.AddScoped<IRedRepositorio>(
    _ => new RepositorioRedSqlServer(cadenaConexion));

builder.Services.AddScoped<
    IRedServicio,
    ServicioRed>();

// V2 - Entidad Corazón y Tablas 1:N Directas
builder.Services.AddScoped<IDocenteRepositorio>(
    _ => new RepositorioDocenteSqlServer(cadenaConexion));
builder.Services.AddScoped<
    IDocenteServicio,
    ServicioDocente>();

builder.Services.AddScoped<IEvaluacionDocenteRepositorio>(
    _ => new RepositorioEvaluacionDocenteSqlServer(cadenaConexion));
builder.Services.AddScoped<
    IEvaluacionDocenteServicio,
    ServicioEvaluacionDocente>();

builder.Services.AddScoped<IReconocimientoRepositorio>(
    _ => new RepositorioReconocimientoSqlServer(cadenaConexion));
builder.Services.AddScoped<
    IReconocimientoServicio,
    ServicioReconocimiento>();

builder.Services.AddScoped<IExperieciaRepositorio>(
    _ => new RepositorioExperieciaSqlServer(cadenaConexion));
builder.Services.AddScoped<
    IExperieciaServicio,
    ServicioExperiecia>();

// V2 - Fase 2: estudios_realizados
builder.Services.AddScoped<IEstudiosRealizadosRepositorio>(
    _ => new RepositorioEstudiosRealizadosSqlServer(cadenaConexion));
builder.Services.AddScoped<
    IEstudiosRealizadosServicio,
    ServicioEstudiosRealizados>();

// V2 - Fase 3: apoyo_profesoral y beca (1:1)
builder.Services.AddScoped<IApoyoProfesoralRepositorio>(
    _ => new RepositorioApoyoProfesoralSqlServer(cadenaConexion));
builder.Services.AddScoped<
    IApoyoProfesoralServicio,
    ServicioApoyoProfesoral>();

builder.Services.AddScoped<IBecaRepositorio>(
    _ => new RepositorioBecaSqlServer(cadenaConexion));
builder.Services.AddScoped<
    IBecaServicio,
    ServicioBeca>();

// V2 - Fase 4: estudio_ac (N:M, PK compuesta, area_conocimiento VARCHAR(10))
builder.Services.AddScoped<IEstudioAcRepositorio>(
    _ => new RepositorioEstudioAcSqlServer(cadenaConexion));
builder.Services.AddScoped<
    IEstudioAcServicio,
    ServicioEstudioAc>();

// V3 - Módulo Administrativo de Usuarios y Roles (Integrante 2)
builder.Services.AddScoped<IRepositorioUsuario>(
    _ => new RepositorioUsuarioSqlServer(cadenaConexion));
builder.Services.AddScoped<IRepositorioRol>(
    _ => new RepositorioRolSqlServer(cadenaConexion));
builder.Services.AddScoped<IServicioUsuario, ServicioUsuario>();
builder.Services.AddScoped<IServicioRol, ServicioRol>();

builder.Services.AddScoped<IDocenteDepartamentoRepositorio>(_ => new RepositorioDocenteDepartamentoSqlServer(cadenaConexion));
builder.Services.AddScoped<IDocenteDepartamentoServicio, ServicioDocenteDepartamento>();
builder.Services.AddScoped<IInteresesFuturosRepositorio>(_ => new RepositorioInteresesFuturosSqlServer(cadenaConexion));
builder.Services.AddScoped<IInteresesFuturosServicio, ServicioInteresesFuturos>();
builder.Services.AddScoped<IRedDocenteRepositorio>(_ => new RepositorioRedDocenteSqlServer(cadenaConexion));
builder.Services.AddScoped<IRedDocenteServicio, ServicioRedDocente>();

// V4 - Módulo de Analítica y Consultas Multitabla
builder.Services.AddScoped<IRepositorioAnalitica>(_ => new RepositorioAnaliticaSqlServer(cadenaConexion));
builder.Services.AddScoped<IServicioAnalitica, ServicioAnalitica>();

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

        if (excepcion is SqlException sqlEx && sqlEx.Number == 547)
        {
            contexto.Response.StatusCode =
                StatusCodes.Status400BadRequest;
            contexto.Response.ContentType = "application/json";

            await contexto.Response.WriteAsJsonAsync(new
            {
                estado = 400,
                mensaje = "Violación de integridad referencial: la entidad foránea especificada no existe o tiene registros relacionados."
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

app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api", () => Results.Json(new
{
    mensaje = "API Gestión Profesoral funcionando",
    version = "v4",
    frontend = "http://localhost:5156/index.html",
    contratos =
        "docs/spec_kit/versiones/v4_dashboard_y_cierre/6_contracts.md"
}));

app.MapGet("/", () => Results.Redirect("/index.html"));

app.UseCors("PermitirTodo");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
