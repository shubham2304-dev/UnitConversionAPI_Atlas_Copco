using FluentValidation;
using FluentValidation.AspNetCore;
using UnitConversionAPI.Middleware;
using UnitConversionAPI.Interfaces;
using UnitConversionAPI.Services;
using UnitConversionAPI.Strategies;
using UnitConversionAPI.Interfaces;
using UnitConversionAPI.Middleware;
using UnitConversionAPI.Services;
using UnitConversionAPI.Strategies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services .AddFluentValidationAutoValidation();

builder.Services .AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddSingleton<IConversionStrategy,  LengthConversionStrategy>();

builder.Services.AddSingleton<IConversionStrategy, WeightConversionStrategy>();

builder.Services.AddSingleton<IConversionStrategy,  TemperatureConversionStrategy>();

builder.Services.AddSingleton<IUnitConversionService, UnitConversionService>();

var app = builder.Build();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();