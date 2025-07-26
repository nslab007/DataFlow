using Common.Logging;
using DataStorageService;
using DataStorageService.StorageDbContext;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.UseSerilogKafkaLogging("DataStorageService");

/*
 Allow the usage of DbContext even in a singleton service
 */
builder.Services.AddPooledDbContextFactory<DataFlowDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("StructuredData")));

builder.Services.AddDataStorage(builder.Configuration);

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
