using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Logistic.Commands;
using Logistic.Helpers;
using Logistic.Repositories;
using Logistic.Services;

namespace Logistic.ViewModels
{
    public class ProductionViewModel : BaseViewModel
    {
        private readonly ProductionRepository _repository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<ProductionOrder> _orders;
        private ProductionOrder _selectedOrder;
        private ObservableCollection<ProductionStage> _stages;
        private ProductionStage _selectedStage;
        private ObservableCollection<Customer> _customers;
        private ObservableCollection<Product> _products;
        private ObservableCollection<ProductionOrderStatus> _orderStatuses;
        private ObservableCollection<ProductionStageType> _stageTypes;
        private ObservableCollection<ProductionStageStatus> _stageStatuses;
        private ObservableCollection<Employee> _employees;
        private ObservableCollection<Equipment> _equipmentItems;

        public ProductionViewModel()
        {
            _repository = new ProductionRepository();
            _lookupRepository = new LookupRepository();

            NewOrderCommand = new RelayCommand(x => CreateNewOrder());
            SaveOrderCommand = new RelayCommand(x => SaveOrder());
            DeleteOrderCommand = new RelayCommand(x => DeleteOrder());
            RefreshCommand = new RelayCommand(x => Refresh());
            ResetStagesCommand = new RelayCommand(x => ResetStages());

            Refresh();
        }

        public ObservableCollection<ProductionOrder> Orders
        {
            get { return _orders; }
            set { SetProperty(ref _orders, value); }
        }

        public ProductionOrder SelectedOrder
        {
            get { return _selectedOrder; }
            set
            {
                if (SetProperty(ref _selectedOrder, value))
                {
                    OnSelectedOrderChanged();
                }
            }
        }

        public ObservableCollection<ProductionStage> Stages
        {
            get { return _stages; }
            set { SetProperty(ref _stages, value); }
        }

        public ProductionStage SelectedStage
        {
            get { return _selectedStage; }
            set { SetProperty(ref _selectedStage, value); }
        }

        public ObservableCollection<Customer> Customers
        {
            get { return _customers; }
            set { SetProperty(ref _customers, value); }
        }

        public ObservableCollection<Product> Products
        {
            get { return _products; }
            set { SetProperty(ref _products, value); }
        }

        public ObservableCollection<ProductionOrderStatus> OrderStatuses
        {
            get { return _orderStatuses; }
            set { SetProperty(ref _orderStatuses, value); }
        }

        public ObservableCollection<ProductionStageType> StageTypes
        {
            get { return _stageTypes; }
            set { SetProperty(ref _stageTypes, value); }
        }

        public ObservableCollection<ProductionStageStatus> StageStatuses
        {
            get { return _stageStatuses; }
            set { SetProperty(ref _stageStatuses, value); }
        }

        public ObservableCollection<Employee> Employees
        {
            get { return _employees; }
            set { SetProperty(ref _employees, value); }
        }

        public ObservableCollection<Equipment> EquipmentItems
        {
            get { return _equipmentItems; }
            set { SetProperty(ref _equipmentItems, value); }
        }

        public RelayCommand NewOrderCommand { get; }

        public RelayCommand SaveOrderCommand { get; }

        public RelayCommand DeleteOrderCommand { get; }

        public RelayCommand RefreshCommand { get; }

        public RelayCommand ResetStagesCommand { get; }

        private void Refresh()
        {
            var selectedId = SelectedOrder != null ? SelectedOrder.ProductionOrderId : 0;

            Customers = new ObservableCollection<Customer>(_lookupRepository.GetCustomers());
            Products = new ObservableCollection<Product>(_lookupRepository.GetProducts());
            OrderStatuses = new ObservableCollection<ProductionOrderStatus>(_lookupRepository.GetProductionOrderStatuses());
            StageTypes = new ObservableCollection<ProductionStageType>(_lookupRepository.GetProductionStageTypes());
            StageStatuses = new ObservableCollection<ProductionStageStatus>(_lookupRepository.GetProductionStageStatuses());
            Employees = new ObservableCollection<Employee>(_lookupRepository.GetEmployees());
            EquipmentItems = new ObservableCollection<Equipment>(_lookupRepository.GetEquipment());
            Orders = new ObservableCollection<ProductionOrder>(_repository.GetOrders());

            SelectedOrder = Orders.FirstOrDefault(x => x.ProductionOrderId == selectedId);
            if (SelectedOrder == null)
            {
                CreateNewOrder();
            }
        }

        private void CreateNewOrder()
        {
            var defaultStatus = OrderStatuses.FirstOrDefault(x => TextMatchHelper.ContainsAny(x.Name, "план", "planned", "new"))
                               ?? OrderStatuses.FirstOrDefault();

            SelectedOrder = new ProductionOrder
            {
                OrderNumber = DocumentNumberHelper.Generate("MO"),
                CustomerId = Customers.FirstOrDefault() != null ? Customers.First().CustomerId : 0,
                ProductId = Products.FirstOrDefault() != null ? Products.First().ProductId : 0,
                Quantity = 1,
                PriorityLevel = 1,
                OrderDate = DateTime.Today,
                Deadline = DateTime.Today.AddDays(14),
                ProductionOrderStatusId = defaultStatus != null ? defaultStatus.ProductionOrderStatusId : 0,
                CreatedByUserId = CurrentUserService.Instance.CurrentUser != null
                    ? (int?)CurrentUserService.Instance.CurrentUser.UserId
                    : null,
                Notes = string.Empty
            };

            ResetStages();
        }

        private void OnSelectedOrderChanged()
        {
            if (SelectedOrder != null && SelectedOrder.ProductionOrderId > 0)
            {
                Stages = new ObservableCollection<ProductionStage>(
                    _repository.GetStages(SelectedOrder.ProductionOrderId));
            }
            else if (Stages == null)
            {
                Stages = new ObservableCollection<ProductionStage>();
            }

            SelectedStage = Stages != null ? Stages.FirstOrDefault() : null;
        }

        private void ResetStages()
        {
            var stageStatus = StageStatuses.FirstOrDefault(x => TextMatchHelper.ContainsAny(x.Name, "план", "new", "planned"))
                              ?? StageStatuses.FirstOrDefault();

            var orderedTypes = new List<ProductionStageType>();
            AddStageTypeByKeywords(orderedTypes, "заготов", "cut", "blank");
            AddStageTypeByKeywords(orderedTypes, "сбор", "assembly");
            AddStageTypeByKeywords(orderedTypes, "тест", "контрол", "test", "quality");
            AddStageTypeByKeywords(orderedTypes, "упаков", "pack");

            foreach (var stageType in StageTypes)
            {
                if (orderedTypes.All(x => x.ProductionStageTypeId != stageType.ProductionStageTypeId))
                {
                    orderedTypes.Add(stageType);
                }
            }

            Stages = new ObservableCollection<ProductionStage>(
                orderedTypes.Take(4).Select((stageType, index) => new ProductionStage
                {
                    ProductionStageTypeId = stageType.ProductionStageTypeId,
                    SequenceNumber = index + 1,
                    PlannedStart = DateTime.Today.AddDays(index),
                    PlannedEnd = DateTime.Today.AddDays(index + 1),
                    ProductionStageStatusId = stageStatus != null ? stageStatus.ProductionStageStatusId : 0,
                    ResponsibleEmployeeId = null,
                    PlannedEquipmentId = null,
                    Notes = string.Empty
                }).ToList());

            SelectedStage = Stages.FirstOrDefault();
        }

        private void AddStageTypeByKeywords(ICollection<ProductionStageType> target, params string[] keywords)
        {
            var match = StageTypes.FirstOrDefault(x => TextMatchHelper.ContainsAny(x.Name, keywords));
            if (match != null && target.All(x => x.ProductionStageTypeId != match.ProductionStageTypeId))
            {
                target.Add(match);
            }
        }

        private void SaveOrder()
        {
            if (SelectedOrder == null)
            {
                return;
            }

            if (SelectedOrder.CustomerId <= 0 ||
                SelectedOrder.ProductId <= 0 ||
                SelectedOrder.Quantity <= 0 ||
                SelectedOrder.ProductionOrderStatusId <= 0)
            {
                MessageBox.Show("Заполните клиента, продукцию, количество и статус заказа.", "Производство", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Stages == null || Stages.Count == 0)
            {
                MessageBox.Show("У заказа должны быть этапы производства.", "Производство", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Stages.Any(x => x.ProductionStageTypeId <= 0 || x.ProductionStageStatusId <= 0))
            {
                MessageBox.Show("Для всех этапов должен быть выбран тип и статус.", "Производство", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                SelectedOrder.CreatedByUserId = CurrentUserService.Instance.CurrentUser != null
                    ? (int?)CurrentUserService.Instance.CurrentUser.UserId
                    : SelectedOrder.CreatedByUserId;

                var id = _repository.SaveOrder(SelectedOrder, Stages.ToList());
                Refresh();
                SelectedOrder = Orders.FirstOrDefault(x => x.ProductionOrderId == id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Производство", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteOrder()
        {
            if (SelectedOrder == null || SelectedOrder.ProductionOrderId == 0)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранный производственный заказ?", "Производство", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repository.DeleteOrder(SelectedOrder.ProductionOrderId);
                Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Производство", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
