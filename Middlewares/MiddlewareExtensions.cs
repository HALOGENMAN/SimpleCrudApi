using System;

namespace SimpleCrudApi.Middlewares;

public static class MiddlewareExtensions
{   
    private const string AllowAllPolicy = "AllowAll";
    public static IServiceCollection AddCorsPolicy(this IServiceCollection services)
    {   

        services.AddCors(options =>
        {
            options.AddPolicy(AllowAllPolicy, policy =>
            {
                policy.AllowAnyOrigin()
                .WithMethods("GET", "POST", "PUT", "DELETE")
                .AllowAnyHeader();
            });
        } );
        
        return services;
    }
    public static IApplicationBuilder mapMiddlweares(this IApplicationBuilder app)
    {
        // Add custom middleware registrations here
        app.UseCors(AllowAllPolicy);
        return app;
    }
}
