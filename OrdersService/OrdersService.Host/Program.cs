using OrdersService.Infrastructure;
using OrdersService.Presentation.Endpoints;
using OrdersService.UseCases;
using VyshMarket.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddUseCases();

var app = builder.Build();

await app.UseMarketAsync();
app.MapOrdersEndpoints();

await app.RunAsync();
