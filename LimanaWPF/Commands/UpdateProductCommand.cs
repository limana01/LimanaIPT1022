using SajorWPF.ViewModels;

namespace SajorWPF.Commands
{
    public class UpdateProductCommand : BaseCommand
    {
        private readonly AddProductViewModel _viewModel;

        public UpdateProductCommand(AddProductViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            _ = _viewModel.UpdateProduct();
        }
    }
}
