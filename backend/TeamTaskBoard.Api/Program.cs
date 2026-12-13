using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TeamTaskBoard.Api.Data;
using TeamTaskBoard.Api.Interfaces;
using TeamTaskBoard.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Register API controllers with one consistent JSON validation error shape.
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var details = context.ModelState
                .Where(kvp => kvp.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            return new BadRequestObjectResult(new
            {
                error = "Validation failed.",
                details
            });
        };
    });

// Configure MySQL database connection.
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is missing."
    );

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        new MySqlServerVersion(new Version(8, 0, 36))
    )
);

// Configure Firebase ID token verification (JWT Bearer).
var firebaseProjectId = builder.Configuration["Firebase:ProjectId"]
    ?? builder.Configuration["FIREBASE_PROJECT_ID"];

if (string.IsNullOrWhiteSpace(firebaseProjectId))
{
    throw new InvalidOperationException(
        "Firebase:ProjectId configuration is missing."
    );
}

var firebaseIssuer = $"https://securetoken.google.com/{firebaseProjectId}";

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = firebaseIssuer;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = firebaseIssuer,
            ValidateAudience = true,
            ValidAudience = firebaseProjectId,
            ValidateLifetime = true
        };
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Unauthorized. Please provide a valid Firebase ID token."
                });
            }
        };
    });

builder.Services.AddAuthorization();

// Configure CORS so the React frontend (local Vite or deployed Vercel) can call this API.
var corsEnv = builder.Configuration["CORS_ALLOWED_ORIGINS"];
var allowedOrigins = !string.IsNullOrWhiteSpace(corsEnv)
    ? corsEnv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Select(o => o.TrimEnd('/'))
        .ToArray()
    : (builder.Configuration
        .GetSection("Cors:AllowedOrigins")
        .Get<string[]>() ?? ["http://localhost:5173"])
        .Select(o => o.TrimEnd('/'))
        .ToArray();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Register application services.
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IReportService, ReportService>();

// Register OpenAPI.
builder.Services.AddOpenApi();

var app = builder.Build();

// Return a consistent JSON error for unexpected server exceptions.
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new
        {
            error = "An unexpected error occurred."
        });
    });
});

// Lightweight health endpoint for cloud hosting health checks (Render/Railway).
app.MapGet("/api/health", () => Results.Ok(new { status = "Healthy" }));

// Development endpoints.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapGet("/api/health/database", async (AppDbContext db) =>
    {
        var connected = await db.Database.CanConnectAsync();

        return connected
            ? Results.Ok(new { status = "Connected" })
            : Results.Json(
                new { error = "Database connection failed." },
                statusCode: StatusCodes.Status503ServiceUnavailable
            );
    });
}

app.UseCors("FrontendPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
