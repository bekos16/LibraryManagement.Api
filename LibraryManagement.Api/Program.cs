using LibraryManagement.Api.Controllers;
using LibraryManagement.Api.Endpoints;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddRouting(options => options.LowercaseUrls = true);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapGet("/", () => new Dictionary<string, string>
    {
        ["message"] = "This is the root"
    })
    .WithName("GetRoot");


app.MapCategoryEndpoints();
app.MapControllers();

app.Run();