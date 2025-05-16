using FrontalService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddFrontalService(builder.Configuration);

// 1. Add CORS services to the container

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAngularDev", builder =>
        {
            builder
            .WithOrigins("http://localhost:4200", "http://localhost:5217")
            .AllowAnyHeader()
            .AllowAnyMethod();
        });
    });
}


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

app.Run();
