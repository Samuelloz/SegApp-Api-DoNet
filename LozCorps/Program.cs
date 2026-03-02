using LozCorps.Services;
using LozCorps.Mapping;
using AutoMapper;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IGuardService, GuardService>();
builder.Services.AddSingleton<AutoMapper.IMapper>(sp =>
{
    var expr = new AutoMapper.MapperConfigurationExpression();
    expr.AddProfile<LozCorps.Mapping.GuardProfile>();

    var loggerFactory = sp.GetRequiredService<ILoggerFactory>();

    var config = new AutoMapper.MapperConfiguration(expr, loggerFactory);

    config.AssertConfigurationIsValid();
    return config.CreateMapper();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
