using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using TurRez.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.



var connectionString = builder.Configuration.GetConnectionString("TurRezDb") ?? throw new InvalidOperationException("TurRezDb connection string bulunamadı");
builder.Services.AddInfrastructure(connectionString);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers().AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

var app = builder.Build();


app.Use(async (context, next) => {

    var sure = Stopwatch.StartNew();


    await next(context);

    Console.WriteLine($"{context.Request.Method} {context.Request.Path} -> {context.Response.StatusCode} ({sure.ElapsedMilliseconds} ms)");

});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
