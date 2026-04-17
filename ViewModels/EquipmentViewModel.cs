using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Logistic.Commands;
using Logistic.Repositories;

namespace Logistic.ViewModels
{
    public class EquipmentViewModel : BaseViewModel
    {
        private readonly EquipmentRepository _repository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<Equipment> _items;
        private Equipment _selectedItem;
        private ObservableCollection<EquipmentType> _equipmentTypes;
        private ObservableCollection<EquipmentStatus> _equipmentStatuses;
        private ObservableCollection<Warehouse> _warehouses;

        public EquipmentViewModel()
        {
            _repository = new EquipmentRepository();
            _lookupRepository = new LookupRepository();
            NewCommand = new RelayCommand(x => CreateNew());
            SaveCommand = new RelayCommand(x => Save());
            DeleteCommand = new RelayCommand(x => Delete());
            RefreshCommand = new RelayCommand(x => Refresh());
            Refresh();
        }

        public ObservableCollection<Equipment> Items
        {
            get { return _items; }
            set { SetProperty(ref _items, value); }
        }

        public Equipment SelectedItem
        {
            get { return _selectedItem; }
            set { SetProperty(ref _selectedItem, value); }
        }

        public ObservableCollection<EquipmentType> EquipmentTypes
        {
            get { return _equipmentTypes; }
            set { SetProperty(ref _equipmentTypes, value); }
        }

        public ObservableCollection<EquipmentStatus> EquipmentStatuses
        {
            get { return _equipmentStatuses; }
            set { SetProperty(ref _equipmentStatuses, value); }
        }

        public ObservableCollection<Warehouse> Warehouses
        {
            get { return _warehouses; }
            set { SetProperty(ref _warehouses, value); }
        }

        public RelayCommand NewCommand { get; }

        public RelayCommand SaveCommand { get; }

        public RelayCommand DeleteCommand { get; }

        public RelayCommand RefreshCommand { get; }

        private void Refresh()
        {
            var selectedId = SelectedItem != null ? SelectedItem.EquipmentId : 0;
            EquipmentTypes = new ObservableCollection<EquipmentType>(_lookupRepository.GetEquipmentTypes());
            EquipmentStatuses = new ObservableCollection<EquipmentStatus>(_lookupRepository.GetEquipmentStatuses());
            Warehouses = new ObservableCollection<Warehouse>(_lookupRepository.GetWarehouses());
            Items = new ObservableCollection<Equipment>(_repository.GetAll());
            SelectedItem = Items.FirstOrDefault(x => x.EquipmentId == selectedId);
            if (SelectedItem == null)
            {
                CreateNew();
            }
        }

        private void CreateNew()
        {
            SelectedItem = new Equipment
            {
                InventoryNumber = string.Empty,
                Model = string.Empty,
                EquipmentTypeId = EquipmentTypes.FirstOrDefault() != null ? EquipmentTypes.First().EquipmentTypeId : 0,
                TechnicalCharacteristics = string.Empty,
                CommissionDate = DateTime.Today,
                EquipmentStatusId = EquipmentStatuses.FirstOrDefault() != null ? EquipmentStatuses.First().EquipmentStatusId : 0,
                PreventiveMaintenanceIntervalDays = 30,
                HourlyOperatingCost = 0,
                CurrentWarehouseId = Warehouses.FirstOrDefault() != null ? (int?)Warehouses.First().WarehouseId : null
            };
        }

        private void Save()
        {
            if (SelectedItem == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(SelectedItem.InventoryNumber) ||
                string.IsNullOrWhiteSpace(SelectedItem.Model) ||
                SelectedItem.EquipmentTypeId <= 0 ||
                SelectedItem.EquipmentStatusId <= 0)
            {
                MessageBox.Show("Заполните инвентарный номер, модель, тип и статус оборудования.", "Оборудование", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var id = _repository.Save(SelectedItem);
                Refresh();
                SelectedItem = Items.FirstOrDefault(x => x.EquipmentId == id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Оборудование", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete()
        {
            if (SelectedItem == null || SelectedItem.EquipmentId == 0)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранную запись?", "Оборудование", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repository.Delete(SelectedItem.EquipmentId);
                Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Оборудование", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
