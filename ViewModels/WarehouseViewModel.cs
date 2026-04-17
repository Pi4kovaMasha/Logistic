using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Logistic.Commands;
using Logistic.Repositories;

namespace Logistic.ViewModels
{
    public class WarehouseViewModel : BaseViewModel
    {
        private readonly WarehouseRepository _repository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<Warehouse> _items;
        private Warehouse _selectedItem;
        private ObservableCollection<WarehouseType> _warehouseTypes;

        public WarehouseViewModel()
        {
            _repository = new WarehouseRepository();
            _lookupRepository = new LookupRepository();
            NewCommand = new RelayCommand(x => CreateNew());
            SaveCommand = new RelayCommand(x => Save());
            DeleteCommand = new RelayCommand(x => Delete());
            RefreshCommand = new RelayCommand(x => Refresh());
            Refresh();
        }

        public ObservableCollection<Warehouse> Items
        {
            get { return _items; }
            set { SetProperty(ref _items, value); }
        }

        public Warehouse SelectedItem
        {
            get { return _selectedItem; }
            set { SetProperty(ref _selectedItem, value); }
        }

        public ObservableCollection<WarehouseType> WarehouseTypes
        {
            get { return _warehouseTypes; }
            set { SetProperty(ref _warehouseTypes, value); }
        }

        public RelayCommand NewCommand { get; }

        public RelayCommand SaveCommand { get; }

        public RelayCommand DeleteCommand { get; }

        public RelayCommand RefreshCommand { get; }

        private void Refresh()
        {
            var selectedId = SelectedItem != null ? SelectedItem.WarehouseId : 0;
            WarehouseTypes = new ObservableCollection<WarehouseType>(_lookupRepository.GetWarehouseTypes());
            Items = new ObservableCollection<Warehouse>(_repository.GetAll());
            SelectedItem = Items.FirstOrDefault(x => x.WarehouseId == selectedId);
            if (SelectedItem == null)
            {
                CreateNew();
            }
        }

        private void CreateNew()
        {
            SelectedItem = new Warehouse
            {
                Name = string.Empty,
                WarehouseTypeId = WarehouseTypes.FirstOrDefault() != null ? WarehouseTypes.First().WarehouseTypeId : 0,
                Location = string.Empty,
                IsActive = true
            };
        }

        private void Save()
        {
            if (SelectedItem == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(SelectedItem.Name) || SelectedItem.WarehouseTypeId <= 0)
            {
                MessageBox.Show("Заполните название и тип склада.", "Склады", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var id = _repository.Save(SelectedItem);
                Refresh();
                SelectedItem = Items.FirstOrDefault(x => x.WarehouseId == id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Склады", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete()
        {
            if (SelectedItem == null || SelectedItem.WarehouseId == 0)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранную запись?", "Склады", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repository.Delete(SelectedItem.WarehouseId);
                Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Склады", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
