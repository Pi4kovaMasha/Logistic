using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Logistic.Commands;
using Logistic.Repositories;

namespace Logistic.ViewModels
{
    public class MaterialViewModel : BaseViewModel
    {
        private readonly MaterialRepository _repository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<Material> _items;
        private Material _selectedItem;
        private ObservableCollection<MaterialType> _materialTypes;
        private ObservableCollection<MeasurementUnit> _measurementUnits;

        public MaterialViewModel()
        {
            _repository = new MaterialRepository();
            _lookupRepository = new LookupRepository();
            NewCommand = new RelayCommand(x => CreateNew());
            SaveCommand = new RelayCommand(x => Save());
            DeleteCommand = new RelayCommand(x => Delete());
            RefreshCommand = new RelayCommand(x => Refresh());
            Refresh();
        }

        public ObservableCollection<Material> Items
        {
            get { return _items; }
            set { SetProperty(ref _items, value); }
        }

        public Material SelectedItem
        {
            get { return _selectedItem; }
            set { SetProperty(ref _selectedItem, value); }
        }

        public ObservableCollection<MaterialType> MaterialTypes
        {
            get { return _materialTypes; }
            set { SetProperty(ref _materialTypes, value); }
        }

        public ObservableCollection<MeasurementUnit> MeasurementUnits
        {
            get { return _measurementUnits; }
            set { SetProperty(ref _measurementUnits, value); }
        }

        public RelayCommand NewCommand { get; }

        public RelayCommand SaveCommand { get; }

        public RelayCommand DeleteCommand { get; }

        public RelayCommand RefreshCommand { get; }

        private void Refresh()
        {
            var selectedId = SelectedItem != null ? SelectedItem.MaterialId : 0;
            MaterialTypes = new ObservableCollection<MaterialType>(_lookupRepository.GetMaterialTypes());
            MeasurementUnits = new ObservableCollection<MeasurementUnit>(_lookupRepository.GetMeasurementUnits());
            Items = new ObservableCollection<Material>(_repository.GetAll());
            SelectedItem = Items.FirstOrDefault(x => x.MaterialId == selectedId);
            if (SelectedItem == null)
            {
                CreateNew();
            }
        }

        private void CreateNew()
        {
            SelectedItem = new Material
            {
                Code = string.Empty,
                Name = string.Empty,
                MaterialTypeId = MaterialTypes.FirstOrDefault() != null ? MaterialTypes.First().MaterialTypeId : 0,
                MeasurementUnitId = MeasurementUnits.FirstOrDefault() != null ? MeasurementUnits.First().MeasurementUnitId : 0,
                MinimumStockLevel = 0,
                CurrentMarketPrice = 0,
                IsActive = true
            };
        }

        private void Save()
        {
            if (SelectedItem == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(SelectedItem.Code) ||
                string.IsNullOrWhiteSpace(SelectedItem.Name) ||
                SelectedItem.MaterialTypeId <= 0 ||
                SelectedItem.MeasurementUnitId <= 0)
            {
                MessageBox.Show("Заполните код, название, тип материала и единицу измерения.", "Материалы", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var id = _repository.Save(SelectedItem);
                Refresh();
                SelectedItem = Items.FirstOrDefault(x => x.MaterialId == id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Материалы", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete()
        {
            if (SelectedItem == null || SelectedItem.MaterialId == 0)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранную запись?", "Материалы", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repository.Delete(SelectedItem.MaterialId);
                Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Материалы", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
