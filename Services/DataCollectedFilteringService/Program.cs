using Common.Logging;
using DataCollectedFilteringService;
using DataCollectedFilteringService.Models.Mongo;
using MongoDbManager;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDataRawFilteringService(builder.Configuration);

builder.UseSerilogKafkaLogging("DataCollectedFilteringService");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

/* Initialize the MongoDb collection for duplication handling */ 
app.ConfigureAppInitializeSpecificMongoDbCollection<AlphaVantageDeduplicationBson>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

