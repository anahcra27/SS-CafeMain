
using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Application.Services;
using SSCafe.MenuManagement.Infrastructure.Data;
using SSCafe.MenuManagement.Infrastructure.Repositories;
using SSCafe.MenuManagement.Infrastructure.Services;
using SSCafe.MenuManagement.Middleware;
using System.Text;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);

// AWS S3 Configuration
// AWS S3 Configuration
var awsConfig = builder.Configuration.GetSection("AWS");

var awsAccessKey = awsConfig["AccessKey"];
var awsSecretKey = awsConfig["SecretKey"];
var awsRegion = awsConfig["Region"];

if (string.IsNullOrWhiteSpace(awsRegion))
{
    throw new Exception("AWS Region is missing.");
}

// Use IAM role/default credentials when available.
// Otherwise, use environment-provided access keys.
AWSCredentials credentials;

if (!string.IsNullOrWhiteSpace(awsAccessKey) &&
    !string.IsNullOrWhiteSpace(awsSecretKey))
{
    credentials = new BasicAWSCredentials(
        awsAccessKey,
        awsSecretKey
    );
}
else
{
    credentials = FallbackCredentialsFactory.GetCredentials();
}

var region = RegionEndpoint.GetBySystemName(awsRegion);

builder.Services.AddSingleton<IAmazonS3>(
    new AmazonS3Client(credentials, region)
);

builder.Services.AddScoped<IFileStorageService, S3StorageService>();

// Controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database Configuration
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("SqlCon")
    )
);

// Dependency Injection
builder.Services.AddScoped<IMenu, MenuRepository>();
builder.Services.AddScoped<MenuService>();

builder.Services.AddScoped<IReview, ReviewRepository>();
builder.Services.AddScoped<ReviewService>();

builder.Services.AddScoped<IHeroBanner, HeroBannerRepository>();
builder.Services.AddScoped<HeroBannerService>();

builder.Services.AddScoped<IAbout, AboutRepository>();
builder.Services.AddScoped<AboutService>();

builder.Services.AddScoped<IAboutFeature, AboutFeatureRepository>();
builder.Services.AddScoped<AboutFeatureService>();

builder.Services.AddScoped<IBookATable, BookATableRepository>();
builder.Services.AddScoped<BookATableService>();

// Serilog
builder.Services.AddSerilog((services, configuration) =>
    configuration
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
);

// JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.ASCII.GetBytes(
                builder.Configuration["Jwt:SecretKey"]
                ?? throw new Exception("JWT SecretKey is missing.")
            )
        )
    };
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Swagger
app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "SSCafe.MenuManagement 1.0"
    );
});

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSerilogRequestLogging();
    app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
  