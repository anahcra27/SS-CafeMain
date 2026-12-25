
using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Application.Services;
using SSCafe.MenuManagement.Infrastructure.Repositories;
using SSCafe.MenuManagement.Infrastructure.Services;
using SSCafe.MenuManagement.Infrastructure.DynamoDB;
using SSCafe.MenuManagement.Middleware;
using System.Text;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);

// ========================================
// AWS CONFIGURATION
// ========================================

var awsAccessKey = builder.Configuration["AWS:AccessKey"];
var awsSecretKey = builder.Configuration["AWS:SecretKey"];

if (string.IsNullOrWhiteSpace(awsAccessKey) ||
    string.IsNullOrWhiteSpace(awsSecretKey))
{
    throw new Exception("AWS credentials are missing.");
}

var credentials = new BasicAWSCredentials(
    awsAccessKey,
    awsSecretKey
);

// AWS Region: Asia Pacific (Sydney)
var region = RegionEndpoint.APSoutheast2;

// ========================================
// AWS S3 CONFIGURATION
// ========================================

builder.Services.AddSingleton<IAmazonS3>(
    new AmazonS3Client(credentials, region)
);

builder.Services.AddScoped<
    IFileStorageService,
    S3StorageService
>();

// ========================================
// AWS DYNAMODB CONFIGURATION
// ========================================

builder.Services.AddSingleton<IAmazonDynamoDB>(
    new AmazonDynamoDBClient(credentials, region)
);

builder.Services.AddScoped<
    Amazon.DynamoDBv2.DataModel.DynamoDBContext>(
    serviceProvider =>
    {
        var dynamoDB = serviceProvider
            .GetRequiredService<IAmazonDynamoDB>();

        return new Amazon.DynamoDBv2.DataModel.DynamoDBContext(
            dynamoDB
        );
    }
);

builder.Services.AddScoped<DynamoDBIdGenerator>();

// ========================================
// CONTROLLERS AND SWAGGER
// ========================================

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

// ========================================
// DYNAMODB REPOSITORIES AND SERVICES
// ========================================

// Menu
builder.Services.AddScoped<IMenu, MenuRepository>();
builder.Services.AddScoped<MenuService>();

// Review
builder.Services.AddScoped<IReview, ReviewRepository>();
builder.Services.AddScoped<ReviewService>();

// Hero Banner
builder.Services.AddScoped<IHeroBanner, HeroBannerRepository>();
builder.Services.AddScoped<HeroBannerService>();

// About
builder.Services.AddScoped<IAbout, AboutRepository>();
builder.Services.AddScoped<AboutService>();

// About Feature
builder.Services.AddScoped<IAboutFeature, AboutFeatureRepository>();
builder.Services.AddScoped<AboutFeatureService>();

// Book A Table
builder.Services.AddScoped<IBookATable, BookATableRepository>();
builder.Services.AddScoped<BookATableService>();

// ========================================
// SERILOG CONFIGURATION
// ========================================

builder.Services.AddSerilog((services, configuration) =>
    configuration
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
);

// ========================================
// JWT AUTHENTICATION
// ========================================

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.ASCII.GetBytes(
                    "sdgfchvjbhvjgfytrdesdxfgcvhjbgyutrdxfcgv bhjgyudtrfcghvbhj"
                )
            )
        };
});

// ========================================
// CORS CONFIGURATION
// ========================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ========================================
// BUILD APPLICATION
// ========================================

var app = builder.Build();

// ========================================
// SWAGGER
// ========================================

app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "SSCafe.MenuManagement 1.0"
    );
});

// ========================================
// MIDDLEWARE
// ========================================

if (app.Environment.IsDevelopment())
{
    app.UseSerilogRequestLogging();

    app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

// ========================================
// MAP CONTROLLERS
// ========================================

app.MapControllers();

// ========================================
// RUN APPLICATION
// ========================================

app.Run();
