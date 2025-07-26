using Common.Logging;
using FrontalService;
using FrontalService.Communication.SignalR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerAndDependencies();

builder.Services.AddFrontalServiceDependencies(builder.Configuration);

builder.UseSerilogKafkaLogging("FrontalService");

// 1. Add CORS services to the container
builder.Services.ConfigureCors(builder.Configuration, builder.Environment.IsDevelopment());
builder.Services.ConfigureAuthentication(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Cors will fail if this is used while working over http
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Add CORS middleware
if (app.Environment.IsDevelopment())
{
    app.UseCors("AllowAngularDev");
}

app.UseAuthorization();

app.MapControllers();

app
    .MapHub<NotificationHub>("/notification-hub")
    .RequireAuthorization();

app.Run();
