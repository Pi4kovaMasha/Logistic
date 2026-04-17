using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Logistic.Commands;
using Logistic.Repositories;

namespace Logistic.ViewModels
{
    public class WorkLogViewModel : BaseViewModel
    {
        private readonly WorkLogRepository _repository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<WorkLog> _items;
        private WorkLog _selectedItem;
        private ObservableCollection<ProductionStage> _stages;
        private ObservableCollection<Employee> _employees;
        private ObservableCollection<TechOperation> _operations;

        public WorkLogViewModel()
        {
            _repository = new WorkLogRepository();
            _lookupRepository = new LookupRepository();

            NewCommand = new RelayCommand(x => CreateNew());
            SaveCommand = new RelayCommand(x => Save());
            DeleteCommand = new RelayCommand(x => Delete());
            RefreshCommand = new RelayCommand(x => Refresh());

            Refresh();
        }

        public ObservableCollection<WorkLog> Items
        {
            get { return _items; }
            set { SetProperty(ref _items, value); }
        }

        public WorkLog SelectedItem
        {
            get { return _selectedItem; }
            set { SetProperty(ref _selectedItem, value); }
        }

        public ObservableCollection<ProductionStage> Stages
        {
            get { return _stages; }
            set { SetProperty(ref _stages, value); }
        }

        public ObservableCollection<Employee> Employees
        {
            get { return _employees; }
            set { SetProperty(ref _employees, value); }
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
            var selectedId = SelectedItem != null ? SelectedItem.WorkLogId : 0;

            Stages = new ObservableCollection<ProductionStage>(_lookupRepository.GetProductionStages());
            Employees = new ObservableCollection<Employee>(_lookupRepository.GetEmployees());
            Operations = new ObservableCollection<TechOperation>(_lookupRepository.GetTechOperations());
            Items = new ObservableCollection<WorkLog>(_repository.GetAll());

            SelectedItem = Items.FirstOrDefault(x => x.WorkLogId == selectedId);
            if (SelectedItem == null)
            {
                CreateNew();
            }
        }

        private void CreateNew()
        {
            SelectedItem = new WorkLog
            {
                ProductionStageId = Stages.FirstOrDefault() != null ? Stages.First().ProductionStageId : 0,
                TechOperationId = Operations.FirstOrDefault() != null ? (int?)Operations.First().TechOperationId : null,
                EmployeeId = Employees.FirstOrDefault() != null ? Employees.First().EmployeeId : 0,
                WorkStart = DateTime.Now,
                WorkEnd = DateTime.Now.AddHours(1),
                HoursWorked = 1,
                ProducedQuantity = 0,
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
                SelectedItem.EmployeeId <= 0 ||
                SelectedItem.WorkEnd < SelectedItem.WorkStart)
            {
                MessageBox.Show("Проверьте этап, сотрудника и период работы.", "WorkLog", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (SelectedItem.HoursWorked <= 0)
                {
                    SelectedItem.HoursWorked = (decimal)Math.Max((SelectedItem.WorkEnd - SelectedItem.WorkStart).TotalHours, 0);
                }

                var id = _repository.Save(SelectedItem);
                Refresh();
                SelectedItem = Items.FirstOrDefault(x => x.WorkLogId == id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "WorkLog", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete()
        {
            if (SelectedItem == null || SelectedItem.WorkLogId == 0)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранную запись журнала работ?", "WorkLog", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repository.Delete(SelectedItem.WorkLogId);
                Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "WorkLog", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
