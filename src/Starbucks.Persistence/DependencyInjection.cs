using Azure.Core;
using Azure.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Starbucks.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<StarbucksDbContext>(opt =>
        {
            //opt.UseSqlite(configuration.GetConnectionString("SqliteDatabase"));
            //opt.UseNpgsql(configuration.GetConnectionString("PostgresDatabase")).UseSnakeCaseNamingConvention();

            var credential = new DefaultAzureCredential();

            var accessToken = credential.GetToken(
                new TokenRequestContext(
                    new[] { "https://database.windows.net/.default" }
                )
            );

            var SqlConnection = new SqlConnection(
                configuration.GetConnectionString("SqlAzureDatabase")
                )
            {
                AccessToken = accessToken.Token
            };

            opt.UseSqlServer(
                SqlConnection, 
                sqlOptions => sqlOptions.EnableRetryOnFailure()
                )
            .UseSnakeCaseNamingConvention();
        }            
        );

        return services;
    }
}
