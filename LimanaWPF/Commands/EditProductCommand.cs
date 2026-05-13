using Domain.Models;
using SajorWPF.ViewModels;

namespace SajorWPF.Commands
{
    public class EditProductCommand : BaseCommand
    {
        private readonly AddProductViewModel _viewModel;

        public EditProductCommand(AddProductViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            if (parameter is Product product)
            {
                _viewModel.LoadProductForEdit(product);
            }
        }
    }
}
