using Domain.Models;
using Domain.Commands;
using Framework.Extensions;

namespace Framework.Commands
{
    public class CreateCommand : ICreateCommand
    {
        private readonly Repository _repository;

        public CreateCommand(Repository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(Product product)
        {
            var parameters = product.ToCreateProductDynamicParameters();
            await _repository.SaveDataAsync("DefaultConnection", "[dbo].[CreateProduct]", parameters);
        }
    }
}
