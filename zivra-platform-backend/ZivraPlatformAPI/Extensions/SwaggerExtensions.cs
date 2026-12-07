using System.Reflection;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using ZivraPlatformAPI.Attributes;

namespace ZivraPlatformAPI.Extensions;

public static class SwaggerExtensions
{
    public static void AddZivraDocumentation(this IServiceCollection services, string customMarkdown)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            // 1. Internal View
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "Zivra Platform API", Version = "v1" });


            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }

            // 2. Public ZGDS View
            options.SwaggerDoc("zgds", new OpenApiInfo
            {
                Title = "Zivra Platform API Documentation",
                Version = "1.0",
                Description = customMarkdown
            });

            // 3. The Filter Logic
            options.DocInclusionPredicate((docName, apiDesc) =>
            {
                if (docName == "v1") return true;

                // Check if the attribute exists on this specific method/controller
                var hasAttribute = apiDesc.ActionDescriptor.EndpointMetadata
                                        .Any(m => m is IncludeInZGDS);

                if (docName == "zgds")
                {
                    return hasAttribute;
                }

                return false;
            });

            // 4 JWT support in Swagger
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\""
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] {}
                }
            });
        });
    }
}
