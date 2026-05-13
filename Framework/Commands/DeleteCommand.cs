using Domain.Models;
using Domain.Commands;
using Framework.Extensions;

namespace Framework.Commands
{
    public class DeleteCommand : IDeleteCommand
    {
        private readonly Repository _repository;

        public DeleteCommand(Repository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(int productId)
        {
            var model = new Product { ProductId = productId };
            var parameters = model.ToDeleteProductDynamicParameters();
            await _repository.SaveDataAsync("DefaultConnection", "[dbo].[DeleteProduct]", parameters);
        }
    }
}
