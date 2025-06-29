using DataCollectionService.Models.Vantage;
using DataRawStorageService;
using DataRawStorageService.Models.Mongo.AlphaVantage;
using MongoDbManager;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.InitializeRawStorageServices(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.ConfigureAppInitializeSpecificMongoDbCollection<NewSentimentResultBson>();
app.ConfigureAppInitializeSpecificMongoDbCollection<FeedBson>();

app.MapControllers();

app.Run();
