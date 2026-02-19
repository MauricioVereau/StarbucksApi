using Azure.Data.Tables;
using Core.mediatOR.Contracts;
using Starbucks.Application.Abstractions;
using Starbucks.Application.Flavors.DTOs;

namespace Starbucks.Application.Flavors.Queries
{
    public class FlavorGet
    {
        public class Query : IRequest<Result<List<FlavorResponse>>> { }

        public class Handler( TableServiceClient tableServiceClient ) : IRequestHandler<Query, Result<List<FlavorResponse>>>
        {
            private readonly TableServiceClient _tableServiceClient = tableServiceClient;
            public Task<Result<List<FlavorResponse>>> Handle(Query request, CancellationToken cancellationToken)
            {
                var flavorCategoriesTableClient = _tableServiceClient.GetTableClient("CafeCategories");
                //var filter = TableClient.CreateQueryFilter($"Id eq 1");

                var filter = "";
                var quantity = 100;

                var flavors = flavorCategoriesTableClient.Query<TableEntity>(filter, quantity, ["Id", "Name", "Description"], cancellationToken);

                var resultados = flavors.AsPages()
                    .SelectMany(page => page.Values)
                    .Select(entity => new FlavorResponse
                    {
                        Id = entity.GetInt64("Id") ?? -1,
                        Name = entity.GetString("Name"),
                        Description = entity.GetString("Description"),
                    }).ToList();

                return Task.FromResult(Result<List<FlavorResponse>>.Success(resultados));
            }
        }
    }
}
