using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Logistic.Commands;
using Logistic.Repositories;

namespace Logistic.ViewModels
{
    public class SupplierViewModel : BaseViewModel
    {
        private readonly SupplierRepository _repository;
        private ObservableCollection<Supplier> _items;
        private Supplier _selectedItem;

        public SupplierViewModel()
        {
            _repository = new SupplierRepository();
            NewCommand = new RelayCommand(x => CreateNew());
            SaveCommand = new RelayCommand(x => Save());
            DeleteCommand = new RelayCommand(x => Delete());
            RefreshCommand = new RelayCommand(x => Refresh());
            Refresh();
        }

        public ObservableCollection<Supplier> Items
        {
            get { return _items; }
            set { SetProperty(ref _items, value); }
        }

        public Supplier SelectedItem
        {
            get { return _selectedItem; }
            set { SetProperty(ref _selectedItem, value); }
        }

        public RelayCommand NewCommand { get; }

        public RelayCommand SaveCommand { get; }

        public RelayCommand DeleteCommand { get; }

        public RelayCommand RefreshCommand { get; }

        private void Refresh()
        {
            var selectedId = SelectedItem != null ? SelectedItem.SupplierId : 0;
            Items = new ObservableCollection<Supplier>(_repository.GetAll());
            SelectedItem = Items.FirstOrDefault(x => x.SupplierId == selectedId);
            if (SelectedItem == null)
            {
                CreateNew();
            }
        }

        private void CreateNew()
        {
            SelectedItem = new Supplier
            {
                TIN = string.Empty,
                Name = string.Empty,
                ContactPerson = string.Empty,
                Phone = string.Empty,
                Email = string.Empty,
                Address = string.Empty,
                ReliabilityRating = 5,
                PaymentTerms = string.Empty,
                MinimumOrderAmount = 0,
                DiscountPercent = 0,
                IsActive = true
            };
        }

        private void Save()
        {
            if (SelectedItem == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(SelectedItem.TIN) || string.IsNullOrWhiteSpace(SelectedItem.Name))
            {
                MessageBox.Show("Заполните ИНН и наименование поставщика.", "Поставщики", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var id = _repository.Save(SelectedItem);
                Refresh();
                SelectedItem = Items.FirstOrDefault(x => x.SupplierId == id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Поставщики", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete()
        {
            if (SelectedItem == null || SelectedItem.SupplierId == 0)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранную запись?", "Поставщики", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repository.Delete(SelectedItem.SupplierId);
                Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Поставщики", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
