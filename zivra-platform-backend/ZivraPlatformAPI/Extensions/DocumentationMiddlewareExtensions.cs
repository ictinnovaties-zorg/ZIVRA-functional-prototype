using Scalar.AspNetCore;

namespace ZivraPlatformAPI.Extensions;

public static class DocumentationMiddlewareExtensions
{
    public static void UseZivraApiDocumentation(this WebApplication app)
    {
        // Generate JSON for everyone
        app.UseSwagger();
        app.MapSwagger("/openapi/{documentName}.json");

        // Public Scalar Docs - Always available (Prod & Dev)
        app.MapScalarApiReference("/docs", options =>
        {
            options.WithTitle("Zivra Platform API Documentation")
                   .WithOpenApiRoutePattern("/openapi/zgds.json")
                   .WithTheme(ScalarTheme.Kepler)
                   .HideTestRequestButton()
                   .DisableAgent()
                   .HideDocumentDownload()
                   .HideDeveloperTools()
                   .HideClientButton();
        });

        // Internal Swagger UI - Only in Dev
        if (app.Environment.IsDevelopment())
        {
            app.UseSwaggerUI();
        }
    }
}
