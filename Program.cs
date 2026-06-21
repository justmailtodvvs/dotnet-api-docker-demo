var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Employee API Endpoint
app.MapGet("/employees", () =>
{
    return new[]
    {
        new
        {
            Id = 1,
            Name = "Venkat",
            Role = "Azure DevOps Engineer"
        },
        new
        {
            Id = 2,
            Name = "Anil",
            Role = "Developer"
        },
        new
        {
            Id = 3,
            Name = "Ravi",
            Role = "Tester"
        }
    };
});

app.Run();