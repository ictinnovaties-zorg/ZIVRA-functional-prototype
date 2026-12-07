using Hl7.Fhir.Model.CdsHooks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using ZivraPlatformAPI.Presentation.V1.Controllers;
using ZivraPlatformAPI.Interfaces;
using ZivraPlatformAPI.Interfaces.Repositories;
using ZivraPlatformAPI.Interfaces.Stream;
using ZivraPlatformAPI.Manager;
using ZivraPlatformAPI.Manager.Patient;
using ZivraPlatformAPI.Manager.Setting;
using ZivraPlatformAPI.Models.Entity;
using ZivraPlatformAPI.Repositories;
using ZivraPlatformAPI.Repository;
using ZivraPlatformAPI.Services;
using ZivraPlatformAPI.Services.AuthServices;
using ZivraPlatformAPI.Services.Mappers;
using ZivraPlatformAPI.Services.StreamServices;
using ZivraPlatformAPI.Presentation.V1.Hubs;
using ZivraPlatformAPI.Extensions;
using ZivraPlatformAPI.Interfaces.Services;
using Azure.Storage.Blobs;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);


        // Load environment variables
        if (builder.Environment.IsDevelopment())
        {
            var envPath = Path.Combine(AppContext.BaseDirectory, ".env");
            if (File.Exists(envPath))
            {
                DotNetEnv.Env.Load(envPath);
            }
        }

        var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY");
        var dbConnectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");

        if (!string.IsNullOrEmpty(jwtKey))
        {
            builder.Configuration["Jwt:Key"] = jwtKey;
        }

        if (!string.IsNullOrEmpty(dbConnectionString))
        {
            builder.Configuration["ConnectionStrings:DefaultConnection"] = dbConnectionString;
        }

        builder.Configuration.AddEnvironmentVariables();

        // Controllers + JSON options
        builder.Services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
            options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        });

        // Swagger
        var v1MarkdownDocsPath = Path.Combine(AppContext.BaseDirectory, "docs", "v1", "public_api_docs.md");
            string v1MarkDown = File.Exists(v1MarkdownDocsPath)
                ? File.ReadAllText(v1MarkdownDocsPath)
                : "The documentation can currently not be found.";

        //configureing swagger (internal) and public (ZGDS) documentation.
        builder.Services.AddZivraDocumentation(v1MarkDown);

        builder.Services.AddApiVersioning(options =>
        {
            options.ReportApiVersions = true;
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1,0);
            options.ApiVersionReader = ApiVersionReader.Combine(
                new HeaderApiVersionReader("X-ZGDS-version")
            );
        });


        // Dependency Injection
        builder.Services.AddScoped<IBvhFileStorageService, BvhFileStorageService>();
        builder.Services.AddSingleton<IBvhFileBlobStorageRepo, BvhFileAzureBlobStorageRepo>();
        builder.Services.AddScoped<ILiveService, LiveService>();
        builder.Services.AddScoped<IStreamManagerService, StreamManagerService>();
        builder.Services.AddScoped<IStreamManagerCacheService, StreamManagerCacheService>();
        builder.Services.AddScoped<IWebSocketHandler, WebSocketSharpHandler>();
        builder.Services.AddScoped<JwtService>();
        builder.Services.AddScoped<GameManager>();
        builder.Services.AddScoped<GameMetricManager>();
        builder.Services.AddScoped<ExerciseManager>();
        builder.Services.AddScoped<SessionManager>();
        builder.Services.AddScoped<ObservationMapper>();
        builder.Services.AddScoped<PatientManager>();
        builder.Services.AddScoped<SettingManager>();
        builder.Services.AddScoped<IVideoUploadService, VideoUploadService>();

        builder.Services.AddProblemDetails();
        builder.Services.AddMemoryCache();

        // ✅ CORS: allow Vite/React frontend (port 5173)
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .SetIsOriginAllowed(_ => true)
                    .AllowCredentials();
            });
        });


        // SignalR
        builder.Services.AddSignalR(hubOptions =>
        {
            if (builder.Environment.IsDevelopment())
            {
                hubOptions.EnableDetailedErrors = true;
            }
        });

        // Database
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

        // Identity + Roles
        builder.Services.AddIdentity<User, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        // Authorization
        builder.Services.AddAuthorization();

        // JWT Authentication
        var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);
        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(key)
            };
            options.Events = new JwtBearerEvents{OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;

                if (!string.IsNullOrEmpty(accessToken) &&
                    path.StartsWithSegments("/RealTime/v1/SessionEvents"))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
        };
    });

        var app = builder.Build();

        // Seed roles and the bootstrap Administrator account
        using (var scope = app.Services.CreateScope())
        {
            await IdentityDataSeeder.SeedAsync(scope.ServiceProvider);
        }

        // Swagger in dev, Scalar docs always
        app.UseZivraApiDocumentation();

        // ✅ Use correct CORS policy
        Console.WriteLine(app.Environment.IsDevelopment() ? "Development" : "Production");
        app.UseHttpsRedirection();
        app.UseCors("AllowAll");

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        // WebSocket endpoints
        app.MapHub<StreamHubController>("/ws");

        app.UseWebSockets();
        app.Map("/ws-sharp", async context =>
        {
            if (context.WebSockets.IsWebSocketRequest)
            {
                using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
                var handler = context.RequestServices.GetRequiredService<IWebSocketHandler>();
                await handler.HandleWebSocketConnection(webSocket);
            }
            else
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
            }
        });

        app.MapHub<SesssionEventsHubV1>("RealTime/v1/SessionEvents");

        app.Run();
    }
}
