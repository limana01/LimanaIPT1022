using SajorWPF.Services;

namespace SajorWPF.Commands
{
    public class OpenAddProductCommand : BaseCommand
    {
        private readonly INavigationService _navigationService;

        public OpenAddProductCommand(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        public override void Execute(object? parameter)
        {
            _navigationService.Navigate();
        }
    }
}
