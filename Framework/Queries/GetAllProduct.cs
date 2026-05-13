using Domain.Models;
using Domain.Queries;

namespace Framework.Queries
{
    public class GetAllProduct : IGetAllProduct
    {
        private readonly Repository _repository;

        public GetAllProduct(Repository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Product>> ExecuteAsync()
        {
            return await _repository.GetDataAsync<Product>("DefaultConnection", "[dbo].[GetAllProducts]", null) ?? Enumerable.Empty<Product>();
        }
    }
}
