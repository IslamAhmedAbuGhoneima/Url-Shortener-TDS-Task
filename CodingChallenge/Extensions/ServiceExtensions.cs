using CodingChallenge.Context;
using CodingChallenge.Service;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace CodingChallenge.Extensions;

public static class ServiceExtensions
{
    public static void AddDbContextService(this IServiceCollection services, IConfiguration configuration)
        => services.AddDbContext<UrlShortenerContext>(opts =>
        {
            var sqlConnection = configuration.GetConnectionString("sqlConnection");
            opts.UseSqlServer(sqlConnection);
        });

    public static void AddUrlService(this IServiceCollection services)
        => services.AddScoped<IUrlService, UrlService>();

    public static void AddCorsConfig(this IServiceCollection services)
        => services.AddCors(opts =>
        {
            opts.AddPolicy("AllowAll",
                policy =>
                {
                    policy.AllowAnyHeader()
                    .AllowAnyOrigin()
                    .AllowAnyMethod();
                });
        });

    public static void AddSwaggerDoc(this IServiceCollection services)
        => services.AddSwaggerGen(c =>
        {
            // Get XML comments path
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            c.IncludeXmlComments(xmlPath);
        });

}
