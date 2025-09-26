using Asp.Versioning;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers().AddNewtonsoftJson();

// Versioning
builder.Services.AddApiVersioning(o=>{
    o.DefaultApiVersion = new ApiVersion(1,0);
    o.AssumeDefaultVersionWhenUnspecified = true;
    o.ReportApiVersions = true;
}).AddApiExplorer();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserRequestValidator>();

// Health Checks
builder.Services.AddHealthChecks();

// CORS (Option A): read frontend origin from env FRONTEND_ORIGIN
var feOrigin = Environment.GetEnvironmentVariable("FRONTEND_ORIGIN");
builder.Services.AddCors(o => {
    o.AddPolicy("AllowFE", b => {
        if (!string.IsNullOrWhiteSpace(feOrigin))
        {
            b.WithOrigins(feOrigin).AllowAnyHeader().AllowAnyMethod();
        }
        else
        {
            // fallback: allow all (no credentials)
            b.SetIsOriginAllowed(_ => true).AllowAnyHeader().AllowAnyMethod();
        }
    });
});

// Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddTransient<GlobalExceptionMiddleware>();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); app.UseSwaggerUI();
}

// app.UseSwagger();
// app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors("AllowFE");

// Minimal endpoints
app.MapHealthEndpoints();
app.MapWeatherEndpoints();

// MVC
app.MapControllers();

app.Run();

// ===== Example services =====
public interface IUserService
{
    Task<object> CreateAsync(CreateUserRequest req);
    Task<object?> GetAsync(Guid id);
}

public class UserService : IUserService
{
    private static readonly Dictionary<Guid, object> Store = new();
    public Task<object> CreateAsync(CreateUserRequest req)
    {
        var id = Guid.NewGuid();
        var user = new { id, req.Name, req.Age, req.Email };
        Store[id] = user;
        return Task.FromResult((object)user);
    }
    public Task<object?> GetAsync(Guid id) => Task.FromResult(Store.TryGetValue(id, out var u) ? u : null);
}