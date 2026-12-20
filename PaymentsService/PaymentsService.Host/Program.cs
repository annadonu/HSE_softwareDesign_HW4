using PaymentsService.Infrastructure;
using PaymentsService.Presentation.Endpoints;
using PaymentsService.UseCases;
using VyshMarket.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddUseCases();

var app = builder.Build();

await app.UseMarketAsync();
app.MapAccountsEndpoints();

await app.RunAsync();
