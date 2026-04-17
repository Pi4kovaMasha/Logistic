using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Logistic.Commands;
using Logistic.Repositories;

namespace Logistic.ViewModels
{
    public class ProductViewModel : BaseViewModel
    {
        private readonly ProductRepository _repository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<Product> _items;
        private Product _selectedItem;
        private ObservableCollection<ProductCategory> _productCategories;
        private ObservableCollection<MeasurementUnit> _measurementUnits;
        private ObservableCollection<ProductStatus> _productStatuses;

        public ProductViewModel()
        {
            _repository = new ProductRepository();
            _lookupRepository = new LookupRepository();
            NewCommand = new RelayCommand(x => CreateNew());
            SaveCommand = new RelayCommand(x => Save());
            DeleteCommand = new RelayCommand(x => Delete());
            RefreshCommand = new RelayCommand(x => Refresh());
            Refresh();
        }

        public ObservableCollection<Product> Items
        {
            get { return _items; }
            set { SetProperty(ref _items, value); }
        }

        public Product SelectedItem
        {
            get { return _selectedItem; }
            set { SetProperty(ref _selectedItem, value); }
        }

        public ObservableCollection<ProductCategory> ProductCategories
        {
            get { return _productCategories; }
            set { SetProperty(ref _productCategories, value); }
        }

        public ObservableCollection<MeasurementUnit> MeasurementUnits
        {
            get { return _measurementUnits; }
            set { SetProperty(ref _measurementUnits, value); }
        }

        public ObservableCollection<ProductStatus> ProductStatuses
        {
            get { return _productStatuses; }
            set { SetProperty(ref _productStatuses, value); }
        }

        public RelayCommand NewCommand { get; }

        public RelayCommand SaveCommand { get; }

        public RelayCommand DeleteCommand { get; }

        public RelayCommand RefreshCommand { get; }

        private void Refresh()
        {
            var selectedId = SelectedItem != null ? SelectedItem.ProductId : 0;
            ProductCategories = new ObservableCollection<ProductCategory>(_lookupRepository.GetProductCategories());
            MeasurementUnits = new ObservableCollection<MeasurementUnit>(_lookupRepository.GetMeasurementUnits());
            ProductStatuses = new ObservableCollection<ProductStatus>(_lookupRepository.GetProductStatuses());
            Items = new ObservableCollection<Product>(_repository.GetAll());
            SelectedItem = Items.FirstOrDefault(x => x.ProductId == selectedId);
            if (SelectedItem == null)
            {
                CreateNew();
            }
        }

        private void CreateNew()
        {
            SelectedItem = new Product
            {
                Article = string.Empty,
                Name = string.Empty,
                ProductCategoryId = ProductCategories.FirstOrDefault() != null ? ProductCategories.First().ProductCategoryId : 0,
                MeasurementUnitId = MeasurementUnits.FirstOrDefault() != null ? MeasurementUnits.First().MeasurementUnitId : 0,
                ProductStatusId = ProductStatuses.FirstOrDefault() != null ? ProductStatuses.First().ProductStatusId : 0,
                StandardPrice = 0,
                LeadTimeDays = 0,
                CreatedAt = DateTime.Now
            };
        }

        private void Save()
        {
            if (SelectedItem == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(SelectedItem.Article) ||
                string.IsNullOrWhiteSpace(SelectedItem.Name) ||
                SelectedItem.ProductCategoryId <= 0 ||
                SelectedItem.MeasurementUnitId <= 0 ||
                SelectedItem.ProductStatusId <= 0)
            {
                MessageBox.Show("Заполните артикул, название, категорию, единицу измерения и статус.", "Продукция", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var id = _repository.Save(SelectedItem);
                Refresh();
                SelectedItem = Items.FirstOrDefault(x => x.ProductId == id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Продукция", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete()
        {
            if (SelectedItem == null || SelectedItem.ProductId == 0)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранную запись?", "Продукция", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repository.Delete(SelectedItem.ProductId);
                Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Продукция", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
