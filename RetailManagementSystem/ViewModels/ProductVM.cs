
using RetailManagementSystem.Components;
using RetailManagementSystem.DTOs;
using RetailManagementSystem.Interfaces;
using RetailManagementSystem.Models;
using RetailManagementSystem.Repositories;
using RetailManagementSystem.Views;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Wpf.Ui.Input;


namespace RetailManagementSystem.ViewModels
{
    public class ProductVM : ViewModelBase
    {
        private readonly IUnitOfWork _unitOfWork;
        
        public PaginationVM Pagination { get; set; } = new PaginationVM();

        private string _filterText;
        public string FilterText
        {
            get => _filterText;
            set
            {
                _filterText = value;
                OnPropertyChanged(nameof(FilterText));
                _ = LoadPagedProductsAsync();
            }
        }

  

        public ObservableCollection<Product> Products { get; set; } = new ObservableCollection<Product>();

        // Fields for input/edit

        private int _id;
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(nameof(Id)); }
        }


        private string _productName;
        public string ProductName
        {
            get => _productName;
            set { _productName = value; OnPropertyChanged(nameof(ProductName)); }
        }


        private string _productDescription;
        public string ProductDescription
        {
            get => _productDescription;
            set { _productDescription = value; OnPropertyChanged(nameof(ProductDescription)); }
        }

        private string _productCategory;
        public string ProductCategory
        {
            get => _productCategory;
            set { _productCategory = value; OnPropertyChanged(nameof(ProductCategory)); }
        }

        private decimal _productPrice;
        public decimal ProductPrice
        {
            get => _productPrice;
            set { _productPrice = value; OnPropertyChanged(nameof(ProductPrice)); }
        }
        private string _selectedCategoryName;
        public string SelectedCategoryName
        {
            get => _selectedCategoryName;
            set
            {
                _selectedCategoryName = value;
                OnPropertyChanged(nameof(SelectedCategoryName));
            }
        }
        private Product _selectedProduct;
        public Product SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;
                OnPropertyChanged(nameof(SelectedProduct));
            }
        }


        public ObservableCollection<string> Categories { get; set; }

        private bool _isAllItemsSelected;
        public bool IsAllItemsSelected
        {
            get => _isAllItemsSelected;
            set
            {
                if(_isAllItemsSelected != value)
                {
                    _isAllItemsSelected = value;
                    OnPropertyChanged(nameof(IsAllItemsSelected));

                    foreach(var product in Products)
                    {
                        product.IsSelected = value;
                    }
                }
            }
        }

        // Commands 
        public ICommand ShowWindowCommand { get; }
        public ICommand AddProductCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand MultipleDeleteCommand { get; }
        public ICommand RefreshCommand { get; }


        public ProductVM(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            Categories = new ObservableCollection<string>(_unitOfWork.Products.GetAllCategories());
            ShowWindowCommand = new RelayCommand(_ => ShowAddProductWindow());
            AddProductCommand = new RelayCommand(async param => await AddProductAsync(param));
            EditCommand = new RelayCommand(async param => await ShowEditProductWindow(param));
            SaveCommand = new RelayCommand(async param => await EditProductAsync(param));
            DeleteCommand = new RelayCommand(async param => await DeleteProductAsync(param));
            MultipleDeleteCommand = new RelayCommand(async _ => await DeleteSelectedProductAsync(), _ => Products.Any(p => p.IsSelected));
            RefreshCommand = new RelayCommand(async _ => await LoadPagedProductsAsync());


            Pagination.PropertyChanged += async (s, e) =>
            {
                if (e.PropertyName == nameof(Pagination.CurrentPage) || e.PropertyName == nameof(Pagination.PageSize))
                    await LoadPagedProductsAsync();
            };

            _ = LoadPagedProductsAsync();
        }

      

        private void ShowAddProductWindow()
        {
            try
            {
                var addWindow = new AddProduct { DataContext = this };
                addWindow.ShowDialog();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error opening Add Product window: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task ShowEditProductWindow(object parameter)
        {
            if (parameter is not Product product)
                return;

            var editVM= App.GetService<ProductVM>();
            editVM.Id = product.Id;
            editVM.ProductName = product.ProductName;
            editVM.ProductDescription = product.Description;
            editVM.ProductCategory = product.Category;
            editVM.ProductPrice = product.Price;

            var editWindow = new EditProduct { DataContext = editVM };
            editWindow.ShowDialog();

            await LoadPagedProductsAsync();
        }

        private async Task EditProductAsync(object parameter)
        {
            try
            {
                var updatedProduct= new Product
                { 
                    Id= Id,
                    ProductName = ProductName,
                    Description = ProductDescription,
                    Category = ProductCategory,
                    Price = ProductPrice
                };
                _unitOfWork.Products.Update(updatedProduct);
                await _unitOfWork.CompleteAsync();
                await LoadPagedProductsAsync();
                MessageBox.Show("Product updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            catch(Exception ex)
            {
                MessageBox.Show($"Error editing product: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private async Task LoadPagedProductsAsync()
        {
            try
            {
                var (pagedProducts, toalCount) = await _unitOfWork.Products.GetPagedProductsAsync(
                    Pagination.CurrentPage,
                    Pagination.PageSize,
                    FilterText
                    );

                Products = new ObservableCollection<Product>(pagedProducts);
                Pagination.TotalCount = toalCount;
                OnPropertyChanged(nameof(Products));
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private async Task AddProductAsync(object parameter)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ProductName))
                {
                    MessageBox.Show("Product Name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var newProduct = new Product
                {
                    ProductName = ProductName,
                    Description = ProductDescription,
                    Category= SelectedCategoryName,
                    Price=ProductPrice
                };

                await _unitOfWork.Products.AddAsync(newProduct);
                await _unitOfWork.CompleteAsync();

                ClearInputs();
                await LoadPagedProductsAsync();

                MessageBox.Show("Product added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error adding product: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

  

       
        private async Task DeleteProductAsync(Object parameter)
        {
            if(parameter is not Product product)
            {
                MessageBox.Show("Please select a product to delete.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;

            }

            var confirm = MessageBox.Show($"Are you sure you want to delete '{product.ProductName}'?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm == MessageBoxResult.Yes)
            {
                try
                {
                    await _unitOfWork.Products.DeleteByIdAsync(product.Id);
                    await _unitOfWork.CompleteAsync();
                    await LoadPagedProductsAsync();
                    MessageBox.Show("Customer deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting product: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

        }

        private async Task DeleteSelectedProductAsync()
        {
            var selectedProducts = Products.Where(p => p.IsSelected).ToList();

            if (!selectedProducts.Any())
            {
                MessageBox.Show("No Products selected", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure to delete {selectedProducts.Count} selected products?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning
                );

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    foreach (var p in selectedProducts)
                    {
                       await _unitOfWork.Products.DeleteByIdAsync(p.Id);
                    }

                    await _unitOfWork.CompleteAsync();
                    await LoadPagedProductsAsync();
                    MessageBox.Show("Products deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting customers: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            }


        private void ClearInputs()
        {
            ProductName = string.Empty;
            ProductDescription=string.Empty;
            SelectedCategoryName = string.Empty;
            ProductPrice = 0;
        }


    }
}