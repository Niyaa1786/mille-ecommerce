namespace Mille.Api.Extensions;

public static class CorsExtensions
{
    public const string FrontendPolicy = "Mille-FE";

    public static IServiceCollection AddCorsPolicy(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(FrontendPolicy, policy =>
            {
                policy.WithOrigins("http://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod();

                policy.WithOrigins("https://mille-ecommerce-fumo.vercel.app")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        return services;
    }
}