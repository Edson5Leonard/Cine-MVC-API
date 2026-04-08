using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TareaCine.Data;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();


//builder.Services
    //.AddApplicationInsightsTelemetryWorkerService()
    //.ConfigureFunctionsApplicationInsights();


builder.Services.AddScoped<CineRepository>();


builder.Build().Run();