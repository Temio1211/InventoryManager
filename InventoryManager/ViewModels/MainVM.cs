using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using InventoryManager.Models;
using InventoryManager.Repositories;
using InventoryManager.Services;
    
namespace InventoryManager.ViewModels
{
    public class MainVM : BaseVM
    {
        private readonly ICategoryRepo _categoryRepo;
        private readonly IProductRepo _productRepo;
        private readonly IMovementRepo _movementRepo;
        private readonly IStockService _stockService;

        private ObservableCollection<Category> _categories;
        public ObservableCollection<Category> Categories
        {
            get { return _categories; }
            set { _categories = value; OnPropertyChanged(); }
        }

        private ObservableCollection<Product> _products;
        public ObservableCollection<Product> Products
        {
            get { return _products; }
            set { _products = value; OnPropertyChanged(); }
        }

        private ObservableCollection<Movement> _movements;
        public ObservableCollection<Movement> Movements
        {
            get { return _movements; }
            set { _movements = value; OnPropertyChanged(); }
        }

        private Category _selectedCategory;
        public Category SelectedCategory
        {
            get { return _selectedCategory; }
            set
            {
                _selectedCategory = value;
                OnPropertyChanged();
                LoadProducts();
            }
        }

        private Product _selectedProduct;
        public Product SelectedProduct
        {
            get { return _selectedProduct; }
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();
                LoadMovements();
            }
        }

        public ICommand AddCategoryCmd { get; }
        public ICommand DeleteCategoryCmd { get; }
        public ICommand AddProductCmd { get; }
        public ICommand AddIncomeCmd { get; }
        public ICommand AddOutcomeCmd { get; }

        public MainVM(ICategoryRepo catRepo, IProductRepo prodRepo,
                      IMovementRepo movRepo, IStockService stockService)
        {
            _categoryRepo = catRepo;
            _productRepo = prodRepo;
            _movementRepo = movRepo;
            _stockService = stockService;

            _categories = new ObservableCollection<Category>();
            _products = new ObservableCollection<Product>();
            _movements = new ObservableCollection<Movement>();

            AddCategoryCmd = new RelayCommand(AddCategoryExecute);
            DeleteCategoryCmd = new RelayCommand(DeleteCategoryExecute, DeleteCategoryCanExecute);
            AddProductCmd = new RelayCommand(AddProductExecute, AddProductCanExecute);
            AddIncomeCmd = new RelayCommand(AddIncomeExecute, AddIncomeCanExecute);
            AddOutcomeCmd = new RelayCommand(AddOutcomeExecute, AddOutcomeCanExecute);

            LoadCategories();
        }

        private void LoadCategories()
        {
            Categories = new ObservableCollection<Category>(_categoryRepo.GetAll().ToList());
        }

        private void LoadProducts()
        {
            if (SelectedCategory == null)
            {
                Products.Clear();
                return;
            }
            Products = new ObservableCollection<Product>(
                _productRepo.GetByCategory(SelectedCategory.Id));
        }

        private void LoadMovements()
        {
            if (SelectedProduct == null)
            {
                Movements.Clear();
                return;
            }
            Movements = new ObservableCollection<Movement>(
                _movementRepo.GetByProduct(SelectedProduct.Id));
        }

        private void AddCategoryExecute(object param)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Название категории:", "Новая категория", "");
            if (string.IsNullOrWhiteSpace(name)) return;

            _categoryRepo.Add(new Category { Name = name.Trim() });
            _categoryRepo.SaveChanges();
            LoadCategories();
        }

        private bool DeleteCategoryCanExecute(object param)
        {
            return SelectedCategory != null;
        }

        private void DeleteCategoryExecute(object param)
        {
            if (SelectedCategory == null) return;
            _categoryRepo.Delete(SelectedCategory);
            _categoryRepo.SaveChanges();
            LoadCategories();
        }

        private bool AddProductCanExecute(object param)
        {
            return SelectedCategory != null;
        }

        private void AddProductExecute(object param)
        {
            if (SelectedCategory == null) return;

            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Название товара:", "Новый товар", "");
            if (string.IsNullOrWhiteSpace(name)) return;

            string sku = Microsoft.VisualBasic.Interaction.InputBox(
                "Артикул (SKU):", "Новый товар", "");
            if (string.IsNullOrWhiteSpace(sku)) return;

            string qtyStr = Microsoft.VisualBasic.Interaction.InputBox(
                "Начальный остаток:", "Новый товар", "0");

            int qty;
            if (!int.TryParse(qtyStr, out qty) || qty < 0)
            {
                MessageBox.Show("Введите целое неотрицательное число.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _productRepo.Add(new Product
            {
                Name = name.Trim(),
                SKU = sku.Trim(),
                Quantity = qty,
                CategoryId = SelectedCategory.Id
            });
            _productRepo.SaveChanges();
            LoadProducts();
        }

        private bool AddIncomeCanExecute(object param)
        {
            return SelectedProduct != null;
        }

        private void AddIncomeExecute(object param)
        {
            if (SelectedProduct == null) return;

            string qtyStr = Microsoft.VisualBasic.Interaction.InputBox(
                "Количество прихода:", "Приход", "1");

            int qty;
            if (!int.TryParse(qtyStr, out qty) || qty <= 0)
            {
                MessageBox.Show("Введите положительное число.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string comment = Microsoft.VisualBasic.Interaction.InputBox(
                "Комментарий:", "Приход", "");

            try
            {
                _stockService.AddIncome(SelectedProduct.Id, qty, comment);
                LoadProducts();
                LoadMovements();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool AddOutcomeCanExecute(object param)
        {
            return SelectedProduct != null;
        }

        private void AddOutcomeExecute(object param)
        {
            if (SelectedProduct == null) return;

            string qtyStr = Microsoft.VisualBasic.Interaction.InputBox(
                "Количество расхода:", "Расход", "1");

            int qty;
            if (!int.TryParse(qtyStr, out qty) || qty <= 0)
            {
                MessageBox.Show("Введите положительное число.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string comment = Microsoft.VisualBasic.Interaction.InputBox(
                "Комментарий:", "Расход", "");

            try
            {
                _stockService.AddOutcome(SelectedProduct.Id, qty, comment);
                LoadProducts();
                LoadMovements();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}