using System.Collections.ObjectModel;
using System.Windows.Input;
using Domain.Commands;
using Domain.Queries;
using Domain.Models;
using SajorWPF.Commands;
using SajorWPF.Services;

namespace SajorWPF.ViewModels
{
    public class AddProductViewModel : BaseViewModel
    {
        private readonly ICreateCommand _createProduct;
        private readonly IGetAllProduct _getAllProduct;
        private readonly IUpdateCommand _updateProduct;
        private readonly IDeleteCommand _deleteProduct;

        private string _productName = string.Empty;
        private string _category = string.Empty;
        private string _quantity = string.Empty;
        private string _price = string.Empty;
        private string _searchText = string.Empty;
        private bool _isEditMode = false;
        private int _currentProductId;
        private ObservableCollection<Product> _allProducts = new();

        public AddProductViewModel(
            ICreateCommand createProduct,
            IGetAllProduct getAllProduct,
            IUpdateCommand updateProduct,
            IDeleteCommand deleteProduct,
            INavigationService homeNavigationService)
        {
            _createProduct = createProduct;
            _getAllProduct = getAllProduct;
            _updateProduct = updateProduct;
            _deleteProduct = deleteProduct;

            Products = new ObservableCollection<Product>();

            SaveCommand = new AddProductCommand(this);
            UpdateCommand = new UpdateProductCommand(this);
            DeleteCommand = new DeleteProductCommand(this);
            EditCommand = new EditProductCommand(this);
            CancelCommand = new OpenHomeCommand(homeNavigationService);

            _ = LoadProductsAsync();
        }

        public ObservableCollection<Product> Products { get; }

        public string ProductName
        {
            get => _productName;
            set { _productName = value; OnPropertyChanged(nameof(ProductName)); }
        }

        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(nameof(Category)); }
        }

        public string Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(nameof(Quantity)); }
        }

        public string Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(nameof(Price)); }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                FilterProducts();
            }
        }

        public bool IsEditMode
        {
            get => _isEditMode;
            set
            {
                _isEditMode = value;
                OnPropertyChanged(nameof(IsEditMode));
                OnPropertyChanged(nameof(IsAddMode));
                OnPropertyChanged(nameof(SaveButtonText));
            }
        }

        public bool IsAddMode => !IsEditMode;
        public string SaveButtonText => IsEditMode ? "Update" : "Save";

        public ICommand SaveCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand CancelCommand { get; }

        public async void SaveProduct()
        {
            if (IsEditMode) { await UpdateProduct(); return; }

            try
            {
                var product = new Product
                {
                    ProductName = ProductName,
                    Category = Category,
                    Quantity = int.TryParse(Quantity, out var qty) ? qty : 0,
                    Price = decimal.TryParse(Price, out var price) ? price : 0
                };

                await _createProduct.ExecuteAsync(product);
                ClearForm();
                await LoadProductsAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error saving product: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public async Task UpdateProduct()
        {
            try
            {
                var product = new Product
                {
                    ProductId = _currentProductId,
                    ProductName = ProductName,
                    Category = Category,
                    Quantity = int.TryParse(Quantity, out var qty) ? qty : 0,
                    Price = decimal.TryParse(Price, out var price) ? price : 0
                };

                await _updateProduct.ExecuteAsync(product);
                ClearForm();
                IsEditMode = false;
                await LoadProductsAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error updating product: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public async void DeleteProduct(Product product)
        {
            try
            {
                await _deleteProduct.ExecuteAsync(product.ProductId);
                await LoadProductsAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error deleting product: {ex.Message}", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public void LoadProductForEdit(Product product)
        {
            _currentProductId = product.ProductId;
            ProductName = product.ProductName;
            Category = product.Category;
            Quantity = product.Quantity.ToString();
            Price = product.Price.ToString();
            IsEditMode = true;
        }

        private void ClearForm()
        {
            ProductName = string.Empty;
            Category = string.Empty;
            Quantity = string.Empty;
            Price = string.Empty;
            IsEditMode = false;
            _currentProductId = 0;
        }

        private async Task LoadProductsAsync()
        {
            var products = await _getAllProduct.ExecuteAsync();
            _allProducts.Clear();
            Products.Clear();
            foreach (var p in products)
            {
                _allProducts.Add(p);
                Products.Add(p);
            }
        }

        private void FilterProducts()
        {
            Products.Clear();
            var list = string.IsNullOrWhiteSpace(SearchText)
                ? _allProducts
                : _allProducts.Where(p =>
                    p.ProductName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

            foreach (var p in list)
                Products.Add(p);
        }
    }
}
