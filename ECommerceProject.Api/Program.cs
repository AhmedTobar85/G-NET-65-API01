using ECommerceProject.Api;
using ECommerceProject.Infrastructure;
using ECommerceProject.UseCases;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPresentation();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();


var app = builder.Build();


app.Run();


