using DotNetEnv;
using System.Text.Json.Serialization;
using Todo.Api.Services.Jwt;
using Todo.Api.Services.Tasks;
using Todo.Api.Services.Categories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;
using Todo.Api.Swagger;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Todo.Api.Repository.User;
using Todo.Api.Services.Auth;
using Todo.Api.Repository.Session;

Env.Load();

var secretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY")
    ?? throw new InvalidOperationException("JWT SecretKey is missing");

var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
    ?? throw new InvalidOperationException("JWT Issuer is missing");

var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
    ?? throw new InvalidOperationException("JWT Audience is missing");

var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
    ?? throw new InvalidOperationException("Connection string missing");

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()
        );
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    options.OperationFilter<BearerOperationFilter>();
});

builder.Services.AddHttpContextAccessor();


builder.Services.AddScoped<IJwtService, JwtService>();


builder.Services.AddScoped<ITasksService, TasksService>(sp =>
{
    var authService = sp.GetRequiredService<IAuthService>();
    return new TasksService(connectionString, authService);
});

builder.Services.AddScoped<ICategoriesService, CategoriesService>(sp =>
{
    var authService = sp.GetRequiredService<IAuthService>();
    return new CategoriesService(connectionString, authService);
});

builder.Services.AddScoped<IUserRepository, UserRepository>(sp => new UserRepository(connectionString));
builder.Services.AddScoped<SessionRepository>(sp => new SessionRepository(connectionString));

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,

            ValidateAudience = true,
            ValidAudience = audience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),

            ClockSkew = TimeSpan.Zero

        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
