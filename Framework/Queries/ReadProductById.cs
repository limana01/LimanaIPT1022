using Dapper;
using Domain.Models;
using Domain.Queries;

namespace Framework.Queries
{
    public class ReadProductById : IReadProductById
    {
        private readonly Repository _repository;

        public ReadProductById(Repository repository)
        {
            _repository = repository;
        }

        public async Task<Product?> ExecuteAsync(int productId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@ProductId", productId);

            var data = await _repository.GetDataAsync<Product>(
                "DefaultConnection",
                "[dbo].[ReadProductById]",
                parameters
            );

            return data?.FirstOrDefault();
        }
    }
}
