using Common.Logging;
using Serilog;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.UseSerilogKafkaLogging("YarpApiGateway");

// Add Yarp reverse proxy
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// NO NEED TO ADD CORS for Yarp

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

/* Console log middleware */
app.Use(async (context, next) =>
{
    Log.Logger.Information(
        "Processing request: {Method} {Path}", 
        context.Request.Method,
        context.Request.Path);
    await next();
});


app.UseAuthorization();

app.MapControllers();

app.UseWebSockets();

// Enable the proxy
app.MapReverseProxy();


app.Run();
