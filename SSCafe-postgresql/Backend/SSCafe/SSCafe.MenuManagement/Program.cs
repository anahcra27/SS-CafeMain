
using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.DynamoDBv2;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Application.Services;
using SSCafe.MenuManagement.Infrastructure.Data;
using SSCafe.MenuManagement.Infrastructure.Repositories;
using SSCafe.MenuManagement.Infrastructure.Services;
using SSCafe.MenuManagement.Infrastructure.DynamoDB;
using System.Text;
using SSCafe.MenuManagement.Middleware;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);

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

var region = RegionEndpoint.APSoutheast2;

// S3 Configuration
builder.Services.AddSingleton<IAmazonS3>(
    new AmazonS3Client(credentials, region)
);

builder.Services.AddScoped<IFileStorageService, S3StorageService>();

// DynamoDB Configuration
builder.Services.AddSingleton<IAmazonDynamoDB>(
    new AmazonDynamoDBClient(credentials, region)
);

builder.Services.AddScoped<DynamoDBContext>();
builder.Services.AddScoped<DynamoDBIdGenerator>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// PostgreSQL - temporarily retained during migration
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseNpgsql(
        builder.Configuration.GetConnectionString("SqlCon")
    )
);

// Existing repositories - temporarily retained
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
builder.Services.AddSerilog((services, configuration) => configuration
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
);

// JWT - unchanged
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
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
                "sdgfchvjbhvjgfytrdesdxfgcvhjbgyutrdxfcgv bhjgyudtrfcghvbhj"
            )
        )
    };
});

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

app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "SSCafe.MenuManagement 1.0"
    );
});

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