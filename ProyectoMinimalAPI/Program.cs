using Interfaces;
using Repositories;
using Services;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.SuppressMapClientErrors = true;
    options.InvalidModelStateResponseFactory = context =>
    {
        var errores = context.ModelState.Values.SelectMany(value => value.Errors)
            .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                ? "Los datos enviados no son válidos."
                : error.ErrorMessage);
        return new BadRequestObjectResult(string.Join(" ", errores));
    };
});
builder.Services.AddOpenApi();

builder.Services.AddSingleton<DBConnection>(serviceProvider =>
{
    string? connectionString = builder.Configuration.GetConnectionString("Secu");
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("Defina la variable de entorno ConnectionStrings__Secu con la cadena de conexión local.");

    return new DBConnection(connectionString);
});

builder.Services.AddScoped<IRepoUsuario, RepoUsuario>();
builder.Services.AddScoped<IRepoEquipo, RepoEquipo>();
builder.Services.AddScoped<IRepoJugador, RepoJugador>();
builder.Services.AddScoped<IRepoPosicion, RepoPosicion>();
builder.Services.AddScoped<IRepoPuntuacion, RepoPuntuacion>();
builder.Services.AddScoped<IRepoPlantilla, RepoPlantilla>();
builder.Services.AddScoped<IRepoPlantillaTitular, RepoPlantillaTitular>();
builder.Services.AddScoped<IRepoPlantillaSuplente, RepoPlantillaSuplente>();

builder.Services.AddScoped<ServiceUsuario>();
builder.Services.AddScoped<ServiceEquipo>();
builder.Services.AddScoped<ServiceJugador>();
builder.Services.AddScoped<ServicePosicion>();
builder.Services.AddScoped<ServicePuntuacion>();
builder.Services.AddScoped<ServicePlantilla>();
builder.Services.AddScoped<ServicePlantillaTitular>();
builder.Services.AddScoped<ServicePlantillaSuplente>();

var app = builder.Build();

app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    context.Response.ContentType = "text/plain; charset=utf-8";
    await context.Response.WriteAsync("Ocurrió un error interno.");
}));
app.UseStatusCodePages(async context =>
{
    var response = context.HttpContext.Response;
    response.ContentType = "text/plain; charset=utf-8";
    var mensaje = response.StatusCode switch
    {
        400 => "La solicitud no es válida.",
        401 => "No autorizado.",
        403 => "Acceso denegado.",
        404 => "No se encontró el recurso solicitado.",
        405 => "El método no está permitido.",
        409 => "La solicitud entra en conflicto con un recurso existente.",
        415 => "El tipo de contenido no es compatible.",
        _ => $"La solicitud falló con el código {response.StatusCode}."
    };
    await response.WriteAsync(mensaje);
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

//app.MapGet("/", () => Results.Redirect("/scalar/v1"));
app.MapControllers();

app.Run();