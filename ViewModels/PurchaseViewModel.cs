using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Logistic.Commands;
using Logistic.Helpers;
using Logistic.Repositories;
using Logistic.Services;

namespace Logistic.ViewModels
{
    public class PurchaseViewModel : BaseViewModel
    {
        private readonly PurchaseRepository _repository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<PurchaseOrder> _orders;
        private PurchaseOrder _selectedOrder;
        private ObservableCollection<PurchaseOrderItem> _orderItems;
        private PurchaseOrderItem _selectedOrderItem;
        private ObservableCollection<Supplier> _suppliers;
        private ObservableCollection<Material> _materials;
        private ObservableCollection<PurchaseOrderStatus> _statuses;
        private ObservableCollection<Warehouse> _warehouses;
        private ObservableCollection<StockBalance> _stockBalances;
        private ObservableCollection<ReceiptDraftItem> _receiptItems;
        private Warehouse _selectedReceiptWarehouse;
        private DateTime _receiptDate;
        private string _receiptNotes;

        public PurchaseViewModel()
        {
            _repository = new PurchaseRepository();
            _lookupRepository = new LookupRepository();

            NewOrderCommand = new RelayCommand(x => CreateNewOrder());
            SaveOrderCommand = new RelayCommand(x => SaveOrder());
            DeleteOrderCommand = new RelayCommand(x => DeleteOrder());
            RefreshCommand = new RelayCommand(x => Refresh());
            AddItemCommand = new RelayCommand(x => AddItem());
            RemoveItemCommand = new RelayCommand(x => RemoveItem());
            PrepareReceiptCommand = new RelayCommand(x => PrepareReceipt());
            SaveReceiptCommand = new RelayCommand(x => SaveReceipt());
            RefreshStockCommand = new RelayCommand(x => LoadStockBalances());

            Refresh();
        }

        public ObservableCollection<PurchaseOrder> Orders
        {
            get { return _orders; }
            set { SetProperty(ref _orders, value); }
        }

        public PurchaseOrder SelectedOrder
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

        public ObservableCollection<PurchaseOrderItem> OrderItems
        {
            get { return _orderItems; }
            set { SetProperty(ref _orderItems, value); }
        }

        public PurchaseOrderItem SelectedOrderItem
        {
            get { return _selectedOrderItem; }
            set { SetProperty(ref _selectedOrderItem, value); }
        }

        public ObservableCollection<Supplier> Suppliers
        {
            get { return _suppliers; }
            set { SetProperty(ref _suppliers, value); }
        }

        public ObservableCollection<Material> Materials
        {
            get { return _materials; }
            set { SetProperty(ref _materials, value); }
        }

        public ObservableCollection<PurchaseOrderStatus> Statuses
        {
            get { return _statuses; }
            set { SetProperty(ref _statuses, value); }
        }

        public ObservableCollection<Warehouse> Warehouses
        {
            get { return _warehouses; }
            set { SetProperty(ref _warehouses, value); }
        }

        public ObservableCollection<StockBalance> StockBalances
        {
            get { return _stockBalances; }
            set { SetProperty(ref _stockBalances, value); }
        }

        public ObservableCollection<ReceiptDraftItem> ReceiptItems
        {
            get { return _receiptItems; }
            set { SetProperty(ref _receiptItems, value); }
        }

        public Warehouse SelectedReceiptWarehouse
        {
            get { return _selectedReceiptWarehouse; }
            set { SetProperty(ref _selectedReceiptWarehouse, value); }
        }

        public DateTime ReceiptDate
        {
            get { return _receiptDate; }
            set { SetProperty(ref _receiptDate, value); }
        }

        public string ReceiptNotes
        {
            get { return _receiptNotes; }
            set { SetProperty(ref _receiptNotes, value); }
        }

        public RelayCommand NewOrderCommand { get; }

        public RelayCommand SaveOrderCommand { get; }

        public RelayCommand DeleteOrderCommand { get; }

        public RelayCommand RefreshCommand { get; }

        public RelayCommand AddItemCommand { get; }

        public RelayCommand RemoveItemCommand { get; }

        public RelayCommand PrepareReceiptCommand { get; }

        public RelayCommand SaveReceiptCommand { get; }

        public RelayCommand RefreshStockCommand { get; }

        private void Refresh()
        {
            var selectedId = SelectedOrder != null ? SelectedOrder.PurchaseOrderId : 0;

            Suppliers = new ObservableCollection<Supplier>(_lookupRepository.GetSuppliers());
            Materials = new ObservableCollection<Material>(_lookupRepository.GetMaterials());
            Statuses = new ObservableCollection<PurchaseOrderStatus>(_lookupRepository.GetPurchaseOrderStatuses());
            Warehouses = new ObservableCollection<Warehouse>(_lookupRepository.GetWarehouses());
            Orders = new ObservableCollection<PurchaseOrder>(_repository.GetOrders());
            LoadStockBalances();

            SelectedOrder = Orders.FirstOrDefault(x => x.PurchaseOrderId == selectedId);
            if (SelectedOrder == null)
            {
                CreateNewOrder();
            }
        }

        private void LoadStockBalances()
        {
            StockBalances = new ObservableCollection<StockBalance>(_repository.GetStockBalances());
        }

        private void CreateNewOrder()
        {
            var defaultStatus = Statuses.FirstOrDefault(x => TextMatchHelper.ContainsAny(x.Name, "нов", "создан", "draft", "new", "open"))
                               ?? Statuses.FirstOrDefault();

            SelectedOrder = new PurchaseOrder
            {
                OrderNumber = DocumentNumberHelper.Generate("PO"),
                SupplierId = Suppliers.FirstOrDefault() != null ? Suppliers.First().SupplierId : 0,
                OrderDate = DateTime.Today,
                ExpectedDeliveryDate = DateTime.Today.AddDays(7),
                PurchaseOrderStatusId = defaultStatus != null ? defaultStatus.PurchaseOrderStatusId : 0,
                PaymentTerms = string.Empty,
                DiscountPercent = 0,
                Notes = string.Empty,
                CreatedByUserId = CurrentUserService.Instance.CurrentUser != null
                    ? (int?)CurrentUserService.Instance.CurrentUser.UserId
                    : null
            };

            OrderItems = new ObservableCollection<PurchaseOrderItem>();
            AddItem();
            ReceiptItems = new ObservableCollection<ReceiptDraftItem>();
            ReceiptDate = DateTime.Today;
            ReceiptNotes = string.Empty;
            SelectedReceiptWarehouse = Warehouses.FirstOrDefault();
        }

        private void OnSelectedOrderChanged()
        {
            if (SelectedOrder != null && SelectedOrder.PurchaseOrderId > 0)
            {
                OrderItems = new ObservableCollection<PurchaseOrderItem>(
                    SelectedOrder.PurchaseOrderItem.OrderBy(x => x.PurchaseOrderItemId).ToList());
            }
            else if (OrderItems == null)
            {
                OrderItems = new ObservableCollection<PurchaseOrderItem>();
            }

            SelectedOrderItem = OrderItems != null ? OrderItems.FirstOrDefault() : null;
            ReceiptItems = new ObservableCollection<ReceiptDraftItem>();
            ReceiptDate = DateTime.Today;
            ReceiptNotes = string.Empty;
            SelectedReceiptWarehouse = Warehouses != null ? Warehouses.FirstOrDefault() : null;
        }

        private void AddItem()
        {
            if (OrderItems == null)
            {
                OrderItems = new ObservableCollection<PurchaseOrderItem>();
            }

            var item = new PurchaseOrderItem
            {
                MaterialId = Materials.FirstOrDefault() != null ? Materials.First().MaterialId : 0,
                OrderedQuantity = 1,
                UnitPrice = 0,
                LineDiscountPercent = 0,
                ExpectedDeliveryDate = SelectedOrder != null ? SelectedOrder.ExpectedDeliveryDate : null
            };

            OrderItems.Add(item);
            SelectedOrderItem = item;
        }

        private void RemoveItem()
        {
            if (SelectedOrderItem == null || OrderItems == null)
            {
                return;
            }

            OrderItems.Remove(SelectedOrderItem);
            SelectedOrderItem = OrderItems.FirstOrDefault();
        }

        private void SaveOrder()
        {
            if (SelectedOrder == null)
            {
                return;
            }

            if (SelectedOrder.SupplierId <= 0 || SelectedOrder.PurchaseOrderStatusId <= 0)
            {
                MessageBox.Show("Выберите поставщика и статус заказа.", "Закупки", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (OrderItems == null || !OrderItems.Any())
            {
                MessageBox.Show("Добавьте хотя бы одну позицию заказа.", "Закупки", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (OrderItems.Any(x => x.MaterialId <= 0 || x.OrderedQuantity <= 0))
            {
                MessageBox.Show("У всех позиций должен быть выбран материал и количество больше нуля.", "Закупки", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                SelectedOrder.CreatedByUserId = CurrentUserService.Instance.CurrentUser != null
                    ? (int?)CurrentUserService.Instance.CurrentUser.UserId
                    : SelectedOrder.CreatedByUserId;

                var id = _repository.SaveOrder(SelectedOrder, OrderItems.ToList());
                Refresh();
                SelectedOrder = Orders.FirstOrDefault(x => x.PurchaseOrderId == id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Закупки", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteOrder()
        {
            if (SelectedOrder == null || SelectedOrder.PurchaseOrderId == 0)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранный заказ поставщику?", "Закупки", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repository.DeleteOrder(SelectedOrder.PurchaseOrderId);
                Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Закупки", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PrepareReceipt()
        {
            if (SelectedOrder == null || SelectedOrder.PurchaseOrderId == 0)
            {
                MessageBox.Show("Сначала выберите сохраненный заказ поставщику.", "Приемка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var items = _repository.BuildReceiptDraftItems(SelectedOrder.PurchaseOrderId);
            ReceiptItems = new ObservableCollection<ReceiptDraftItem>(items);
            ReceiptDate = DateTime.Today;
            ReceiptNotes = string.Empty;
            SelectedReceiptWarehouse = Warehouses.FirstOrDefault();

            if (!ReceiptItems.Any())
            {
                MessageBox.Show("Для выбранного заказа нет позиций.", "Приемка", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void SaveReceipt()
        {
            if (SelectedOrder == null || SelectedOrder.PurchaseOrderId == 0)
            {
                MessageBox.Show("Выберите сохраненный заказ поставщику.", "Приемка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedReceiptWarehouse == null)
            {
                MessageBox.Show("Выберите склад приемки.", "Приемка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ReceiptItems == null || !ReceiptItems.Any(x => x.ReceiveQuantity > 0 || x.AcceptedQuantity > 0 || x.DefectiveQuantity > 0))
            {
                MessageBox.Show("Укажите количество хотя бы по одной строке приемки.", "Приемка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _repository.SaveReceipt(
                    SelectedOrder.PurchaseOrderId,
                    SelectedReceiptWarehouse.WarehouseId,
                    ReceiptDate,
                    ReceiptNotes,
                    CurrentUserService.Instance.CurrentUser != null
                        ? (int?)CurrentUserService.Instance.CurrentUser.UserId
                        : null,
                    ReceiptItems.ToList());

                MessageBox.Show("Приемка сохранена, остатки обновлены.", "Приемка", MessageBoxButton.OK, MessageBoxImage.Information);
                Refresh();
                SelectedOrder = Orders.FirstOrDefault(x => x.PurchaseOrderId == SelectedOrder.PurchaseOrderId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Приемка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
