using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Logistic.Commands;
using Logistic.Helpers;
using Logistic.Repositories;

namespace Logistic.ViewModels
{
    public class QualityDefectViewModel : BaseViewModel
    {
        private readonly QualityDefectRepository _repository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<QualityDefect> _items;
        private QualityDefect _selectedItem;
        private ObservableCollection<ProductionStage> _stages;
        private ObservableCollection<PurchaseReceiptItem> _receiptItems;
        private ObservableCollection<Material> _materials;
        private ObservableCollection<Product> _products;
        private ObservableCollection<Employee> _employees;
        private ObservableCollection<DefectResolutionStatus> _statuses;

        public QualityDefectViewModel()
        {
            _repository = new QualityDefectRepository();
            _lookupRepository = new LookupRepository();

            NewCommand = new RelayCommand(x => CreateNew());
            SaveCommand = new RelayCommand(x => Save());
            DeleteCommand = new RelayCommand(x => Delete());
            RefreshCommand = new RelayCommand(x => Refresh());

            Refresh();
        }

        public ObservableCollection<QualityDefect> Items
        {
            get { return _items; }
            set { SetProperty(ref _items, value); }
        }

        public QualityDefect SelectedItem
        {
            get { return _selectedItem; }
            set { SetProperty(ref _selectedItem, value); }
        }

        public ObservableCollection<ProductionStage> Stages
        {
            get { return _stages; }
            set { SetProperty(ref _stages, value); }
        }

        public ObservableCollection<PurchaseReceiptItem> ReceiptItems
        {
            get { return _receiptItems; }
            set { SetProperty(ref _receiptItems, value); }
        }

        public ObservableCollection<Material> Materials
        {
            get { return _materials; }
            set { SetProperty(ref _materials, value); }
        }

        public ObservableCollection<Product> Products
        {
            get { return _products; }
            set { SetProperty(ref _products, value); }
        }

        public ObservableCollection<Employee> Employees
        {
            get { return _employees; }
            set { SetProperty(ref _employees, value); }
        }

        public ObservableCollection<DefectResolutionStatus> Statuses
        {
            get { return _statuses; }
            set { SetProperty(ref _statuses, value); }
        }

        public RelayCommand NewCommand { get; }

        public RelayCommand SaveCommand { get; }

        public RelayCommand DeleteCommand { get; }

        public RelayCommand RefreshCommand { get; }

        private void Refresh()
        {
            var selectedId = SelectedItem != null ? SelectedItem.QualityDefectId : 0;

            Stages = new ObservableCollection<ProductionStage>(_lookupRepository.GetProductionStages());
            ReceiptItems = new ObservableCollection<PurchaseReceiptItem>(_lookupRepository.GetPurchaseReceiptItems());
            Materials = new ObservableCollection<Material>(_lookupRepository.GetMaterials());
            Products = new ObservableCollection<Product>(_lookupRepository.GetProducts());
            Employees = new ObservableCollection<Employee>(_lookupRepository.GetEmployees());
            Statuses = new ObservableCollection<DefectResolutionStatus>(_lookupRepository.GetDefectResolutionStatuses());
            Items = new ObservableCollection<QualityDefect>(_repository.GetAll());

            SelectedItem = Items.FirstOrDefault(x => x.QualityDefectId == selectedId);
            if (SelectedItem == null)
            {
                CreateNew();
            }
        }

        private void CreateNew()
        {
            var defaultStatus = Statuses.FirstOrDefault(x => TextMatchHelper.ContainsAny(x.Name, "нов", "open", "new"))
                               ?? Statuses.FirstOrDefault();

            SelectedItem = new QualityDefect
            {
                DefectNumber = DocumentNumberHelper.Generate("DEF"),
                DefectDate = DateTime.Today,
                DefectQuantity = 1,
                Description = string.Empty,
                DefectResolutionStatusId = defaultStatus != null ? defaultStatus.DefectResolutionStatusId : 0,
                Decision = string.Empty,
                ReworkRequired = false,
                CostImpact = 0
            };
        }

        private void Save()
        {
            if (SelectedItem == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(SelectedItem.Description) ||
                SelectedItem.DefectQuantity <= 0 ||
                SelectedItem.DefectResolutionStatusId <= 0)
            {
                MessageBox.Show("Заполните описание, количество дефекта и статус решения.", "Дефекты", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var id = _repository.Save(SelectedItem);
                Refresh();
                SelectedItem = Items.FirstOrDefault(x => x.QualityDefectId == id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Дефекты", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete()
        {
            if (SelectedItem == null || SelectedItem.QualityDefectId == 0)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранный дефект?", "Дефекты", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repository.Delete(SelectedItem.QualityDefectId);
                Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Дефекты", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
