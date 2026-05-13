using System.Windows.Input;
using SajorWPF.Commands;
using SajorWPF.Services;

namespace SajorWPF.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        public ICommand NavigateAddProductCommand { get; }

        public HomeViewModel(INavigationService addProductNavigationService)
        {
            NavigateAddProductCommand = new OpenAddProductCommand(addProductNavigationService);
        }
    }
}
