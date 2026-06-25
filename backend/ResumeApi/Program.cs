using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:8888")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");

var projects = new[]
{
    new
    {
        Id = 1,
        Title = "HTML/CSS Resume",
        Description = "Responsive portfolio built with semantic HTML and CSS",
        TechStack = "HTML, CSS, Javascript",
        GitHubUrl = "https://github.com/Stomaticapollo00/interactive-resume"
    }
};

app.MapGet("/api/projects", () => projects)
    .WithName("GetProjects");

app.Run();
