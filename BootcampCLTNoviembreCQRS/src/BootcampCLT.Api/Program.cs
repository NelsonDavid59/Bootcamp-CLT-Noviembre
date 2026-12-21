
using BootcampCLT;
using BootcampCLT.Api.Endpoints.Products;
using BootcampCLT.Api.Logging;
using BootcampCLT.Infrastructure;
using Scalar.AspNetCore;
using Serilog;
using BootcampCLT.Api.Middleware;
using BootcampCLTNoviembre.Api.ExceptionHandling;

Log.Logger = SerilogConfiguration.CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, _, logger) =>
        SerilogConfiguration.Configure(logger, context.Configuration, context.HostingEnvironment));

    // Add services to the container.
    // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    builder.Services.AddOpenApi();
    builder.Services.AddProblemDetails();

    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

    // Application
    builder.Services.AddApplication();

    // Infrastructure
    builder.Services.AddInfrastructure(builder.Configuration);

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
    }

    app.UseHttpsRedirection();

    app.UseMiddleware<RequestLoggingMiddleware>();
    app.UseExceptionHandler();

    app.MapProducts();
    
    Log.Information("Iniciando {Application} en entorno {Environment}",
        SerilogConfiguration.ApplicationName, app.Environment.EnvironmentName);
    app.Run();
    return 0;
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "La aplicacion termino inesperadamente durante el arranque");
    return 1;
}
finally
{
    // Vacia los buffers de los sinks asincronos (Seq) antes de salir.
    Log.CloseAndFlush();
}