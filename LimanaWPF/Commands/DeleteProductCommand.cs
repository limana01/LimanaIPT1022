using Domain.Models;
using SajorWPF.ViewModels;

namespace SajorWPF.Commands
{
    public class DeleteProductCommand : BaseCommand
    {
        private readonly AddProductViewModel _viewModel;

        public DeleteProductCommand(AddProductViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            if (parameter is Product product)
            {
                _viewModel.DeleteProduct(product);
            }
        }
    }
}
