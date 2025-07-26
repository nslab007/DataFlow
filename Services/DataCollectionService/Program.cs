using Common.Logging;
using DataCollectionService;
using DataCollectionService.Configurations.AlphaVantage;
using DataCollectionService.DbContexts;
using DataCollectionService.Models.Vantage;
using DataCollectionService.Services.Workers;
using Kafka.Producer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.UseSerilogKafkaLogging("DataCollectionService");

builder.Services
    .AddPooledDbContextFactory<DataCollectionDbContext>((serviceProvider, dbContextOptionBuilder) =>
    dbContextOptionBuilder.UseNpgsql(builder.Configuration.GetConnectionString("DataCollectionDb")));

builder.Services.AddDataProviderListener(builder.Configuration);
builder.Services.ConfigureWorkers<WorkerBackgroundService<AlphaVantageNewSentimentResult, AlphaVantageOptions>>(builder.Configuration);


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
