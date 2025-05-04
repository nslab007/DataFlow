using DataCollectionService.Models.Vantage;
using DataStorageService.MessageHandlers;
using DataStorageService.Services;
using DataStorageService.StorageDbContext;
using Kafka.Producer;
using Microsoft.EntityFrameworkCore;
using Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

/*
 Allow the usage of DbContext even in a singleton service
 */
builder.Services.AddPooledDbContextFactory<DataFlowDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("StructuredData")));

builder.Services
    .AddKafkaConsumer<RawDataEnveloppe<AlphaVantageNewSentimentResult>, AlphaVantageNewsSentimentProcessedMessageHandler>(builder.Configuration);

builder.Services.AddScoped<INewSentimentPersitenceService, NewSentimentPersitenceService>();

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
