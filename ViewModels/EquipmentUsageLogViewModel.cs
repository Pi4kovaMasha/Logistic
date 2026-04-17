using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Logistic.Commands;
using Logistic.Repositories;

namespace Logistic.ViewModels
{
    public class EquipmentUsageLogViewModel : BaseViewModel
    {
        private readonly EquipmentUsageLogRepository _repository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<EquipmentUsageLog> _items;
        private EquipmentUsageLog _selectedItem;
        private ObservableCollection<ProductionStage> _stages;
        private ObservableCollection<Equipment> _equipments;
        private ObservableCollection<TechOperation> _operations;

        public EquipmentUsageLogViewModel()
        {
            _repository = new EquipmentUsageLogRepository();
            _lookupRepository = new LookupRepository();

            NewCommand = new RelayCommand(x => CreateNew());
            SaveCommand = new RelayCommand(x => Save());
            DeleteCommand = new RelayCommand(x => Delete());
            RefreshCommand = new RelayCommand(x => Refresh());

            Refresh();
        }

        public ObservableCollection<EquipmentUsageLog> Items
        {
            get { return _items; }
            set { SetProperty(ref _items, value); }
        }

        public EquipmentUsageLog SelectedItem
        {
            get { return _selectedItem; }
            set { SetProperty(ref _selectedItem, value); }
        }

        public ObservableCollection<ProductionStage> Stages
        {
            get { return _stages; }
            set { SetProperty(ref _stages, value); }
        }

        public ObservableCollection<Equipment> Equipments
        {
            get { return _equipments; }
            set { SetProperty(ref _equipments, value); }
        }

        public ObservableCollection<TechOperation> Operations
        {
            get { return _operations; }
            set { SetProperty(ref _operations, value); }
        }

        public RelayCommand NewCommand { get; }

        public RelayCommand SaveCommand { get; }

        public RelayCommand DeleteCommand { get; }

        public RelayCommand RefreshCommand { get; }

        private void Refresh()
        {
            var selectedId = SelectedItem != null ? SelectedItem.EquipmentUsageLogId : 0;

            Stages = new ObservableCollection<ProductionStage>(_lookupRepository.GetProductionStages());
            Equipments = new ObservableCollection<Equipment>(_lookupRepository.GetEquipment());
            Operations = new ObservableCollection<TechOperation>(_lookupRepository.GetTechOperations());
            Items = new ObservableCollection<EquipmentUsageLog>(_repository.GetAll());

            SelectedItem = Items.FirstOrDefault(x => x.EquipmentUsageLogId == selectedId);
            if (SelectedItem == null)
            {
                CreateNew();
            }
        }

        private void CreateNew()
        {
            SelectedItem = new EquipmentUsageLog
            {
                ProductionStageId = Stages.FirstOrDefault() != null ? Stages.First().ProductionStageId : 0,
                TechOperationId = Operations.FirstOrDefault() != null ? (int?)Operations.First().TechOperationId : null,
                EquipmentId = Equipments.FirstOrDefault() != null ? Equipments.First().EquipmentId : 0,
                UsageStart = DateTime.Now,
                UsageEnd = DateTime.Now.AddHours(1),
                HoursUsed = 1,
                Notes = string.Empty
            };
        }

        private void Save()
        {
            if (SelectedItem == null)
            {
                return;
            }

            if (SelectedItem.ProductionStageId <= 0 ||
                SelectedItem.EquipmentId <= 0 ||
                SelectedItem.UsageEnd < SelectedItem.UsageStart)
            {
                MessageBox.Show("Проверьте этап, оборудование и период использования.", "EquipmentUsageLog", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (SelectedItem.HoursUsed <= 0)
                {
                    SelectedItem.HoursUsed = (decimal)Math.Max((SelectedItem.UsageEnd - SelectedItem.UsageStart).TotalHours, 0);
                }

                var id = _repository.Save(SelectedItem);
                Refresh();
                SelectedItem = Items.FirstOrDefault(x => x.EquipmentUsageLogId == id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "EquipmentUsageLog", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete()
        {
            if (SelectedItem == null || SelectedItem.EquipmentUsageLogId == 0)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранную запись журнала оборудования?", "EquipmentUsageLog", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repository.Delete(SelectedItem.EquipmentUsageLogId);
                Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "EquipmentUsageLog", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
