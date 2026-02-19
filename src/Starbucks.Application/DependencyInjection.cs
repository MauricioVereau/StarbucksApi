using Azure.Data.Tables;
using Core.Mappy.Extensions;
using Core.mediatOR;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Starbucks.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMediator(typeof(DependencyInjection).Assembly);
        services.AddMapper();
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped(sp =>
        {
            return new TableServiceClient(
                configuration.GetConnectionString("StorageAzure")
             );
        });

        return services;
    }
}
