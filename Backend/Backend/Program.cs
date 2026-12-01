using Backend.Data;
using Microsoft.EntityFrameworkCore;

DotNetEnv.Env.Load(Path.Combine(Directory.GetCurrentDirectory(), ".env"));

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var databaseSettings = new[]
{
    "DB_HOST",
    "DB_PORT",
    "DB_NAME",
    "DB_USER",
    "DB_PASSWORD"
};
var missingSettings = databaseSettings
    .Where(name => string.IsNullOrWhiteSpace(builder.Configuration[name]))
    .ToArray();

if (missingSettings.Length > 0)
{
    throw new InvalidOperationException(
        $"Missing required database environment variables: {string.Join(", ", missingSettings)}");
}

if (!uint.TryParse(builder.Configuration["DB_PORT"], out var databasePort))
{
    throw new InvalidOperationException("DB_PORT must be a valid port number.");
}

var connectionString = new MySql.Data.MySqlClient.MySqlConnectionStringBuilder
{
    Server = builder.Configuration["DB_HOST"],
    Port = databasePort,
    Database = builder.Configuration["DB_NAME"],
    UserID = builder.Configuration["DB_USER"],
    Password = builder.Configuration["DB_PASSWORD"]
}.ConnectionString;

builder.Services.AddDbContext<FeedbackDbContext>(options =>
    options.UseMySQL(connectionString));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularOrigin", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:4200",
                "https://localhost:4200"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AngularOrigin");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<FeedbackDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

app.Run();