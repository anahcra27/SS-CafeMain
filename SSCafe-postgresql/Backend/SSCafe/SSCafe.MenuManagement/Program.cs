using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;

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

// ================= BOOTSTRAP LOGGER =================

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);

// ================= AWS CONFIGURATION =================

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

// ================= AWS S3 =================

builder.Services.AddSingleton<IAmazonS3>(
    new AmazonS3Client(credentials, region)
);

builder.Services.AddScoped<IFileStorageService, S3StorageService>();

// ================= AWS DYNAMODB =================

builder.Services.AddSingleton<IAmazonDynamoDB>(
    new AmazonDynamoDBClient(credentials, region)
);

builder.Services.AddSingleton<IDynamoDBContext>(services =>
{
    var client = services.GetRequiredService<IAmazonDynamoDB>();

    return new DynamoDBContext(client);
});

// ================= CONTROLLERS =================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ================= POSTGRESQL =================

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("SqlCon")
    );
});

// ================= MENU =================

builder.Services.AddScoped<IMenu, MenuRepository>();
builder.Services.AddScoped<MenuService>();

// ================= REVIEW =================

builder.Services.AddScoped<IReview, ReviewRepository>();
builder.Services.AddScoped<ReviewService>();

// ================= HERO BANNER =================

builder.Services.AddScoped<IHeroBanner, HeroBannerRepository>();
builder.Services.AddScoped<HeroBannerService>();

// ================= ABOUT =================

// Keep PostgreSQL repository until DynamoDB repository is ready.
builder.Services.AddScoped<IAbout, AboutRepository>();
builder.Services.AddScoped<AboutService>();

// ================= ABOUT FEATURE =================

builder.Services.AddScoped<IAboutFeature, AboutFeatureRepository>();
builder.Services.AddScoped<AboutFeatureService>();

// ================= BOOK A TABLE =================

builder.Services.AddScoped<IBookATable, BookATableRepository>();
builder.Services.AddScoped<BookATableService>();

// ================= SERILOG =================

builder.Services.AddSerilog((services, configuration) =>
    configuration
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
);

// ================= JWT AUTHENTICATION =================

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
                "sdgfchvjbhvjgfytrdesdxfgcvhjbgyutrdxfcgv bhjgyudtrfcghvbhj"
            )
        )
    };
});

builder.Services.AddAuthorization();

// ================= CORS =================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ================= BUILD APPLICATION =================

var app = builder.Build();

// ================= SWAGGER =================

app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "SSCafe.MenuManagement 1.0"
    );
});

// ================= MIDDLEWARE =================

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