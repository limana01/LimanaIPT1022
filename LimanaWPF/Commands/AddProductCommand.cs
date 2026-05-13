using SajorWPF.ViewModels;

namespace SajorWPF.Commands
{
    public class AddProductCommand : BaseCommand
    {
        private readonly AddProductViewModel _viewModel;

        public AddProductCommand(AddProductViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            _viewModel.SaveProduct();
        }
    }
}
