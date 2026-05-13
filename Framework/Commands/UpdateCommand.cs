using Domain.Models;
using Domain.Commands;
using Framework.Extensions;

namespace Framework.Commands
{
    public class UpdateCommand : IUpdateCommand
    {
        private readonly Repository _repository;

        public UpdateCommand(Repository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(Product product)
        {
            var parameters = product.ToProductDynamicParameters();
            await _repository.SaveDataAsync("DefaultConnection", "[dbo].[UpdateProduct]", parameters);
        }
    }
}
