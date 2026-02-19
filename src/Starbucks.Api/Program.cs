using Core.Mappy.Extensions;
using Core.Mappy.Interfaces;
using Starbucks.Api.Extensions;
using Starbucks.Api.Middleware;
using Starbucks.Application;
using Starbucks.Application.Categories.DTOs;
using Starbucks.Persistence;

var builder = WebApplication.CreateBuilder(args);
var environment = builder.Environment;

builder.Services.AddControllers();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddApplication(builder.Configuration);
builder.Services.AddOpenApi();

var app = builder.Build();

var mapper = app.Services.GetRequiredService<IMapper>();
mapper.RegisterMappings(typeof(CategoryMappingProfile).Assembly);

await app.AppyMigration(environment);

app.MapControllers();
app.MapOpenApi();

app.UseSwaggerUI( option =>
{
    option.SwaggerEndpoint("/openapi/v1.json", "Documentacion de Starbucks");
});

app.UseMiddleware<ExceptionHandlingMiddelware>();

app.Run();
