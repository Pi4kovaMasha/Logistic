using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Logistic.Commands;
using Logistic.Repositories;

namespace Logistic.ViewModels
{
    public class EmployeeViewModel : BaseViewModel
    {
        private readonly EmployeeRepository _repository;
        private readonly LookupRepository _lookupRepository;
        private ObservableCollection<Employee> _items;
        private Employee _selectedItem;
        private ObservableCollection<Department> _departments;
        private ObservableCollection<WageType> _wageTypes;
        private ObservableCollection<EmployeeStatus> _employeeStatuses;

        public EmployeeViewModel()
        {
            _repository = new EmployeeRepository();
            _lookupRepository = new LookupRepository();
            NewCommand = new RelayCommand(x => CreateNew());
            SaveCommand = new RelayCommand(x => Save());
            DeleteCommand = new RelayCommand(x => Delete());
            RefreshCommand = new RelayCommand(x => Refresh());
            Refresh();
        }

        public ObservableCollection<Employee> Items
        {
            get { return _items; }
            set { SetProperty(ref _items, value); }
        }

        public Employee SelectedItem
        {
            get { return _selectedItem; }
            set { SetProperty(ref _selectedItem, value); }
        }

        public ObservableCollection<Department> Departments
        {
            get { return _departments; }
            set { SetProperty(ref _departments, value); }
        }

        public ObservableCollection<WageType> WageTypes
        {
            get { return _wageTypes; }
            set { SetProperty(ref _wageTypes, value); }
        }

        public ObservableCollection<EmployeeStatus> EmployeeStatuses
        {
            get { return _employeeStatuses; }
            set { SetProperty(ref _employeeStatuses, value); }
        }

        public RelayCommand NewCommand { get; }

        public RelayCommand SaveCommand { get; }

        public RelayCommand DeleteCommand { get; }

        public RelayCommand RefreshCommand { get; }

        private void Refresh()
        {
            var selectedId = SelectedItem != null ? SelectedItem.EmployeeId : 0;
            Departments = new ObservableCollection<Department>(_lookupRepository.GetDepartments());
            WageTypes = new ObservableCollection<WageType>(_lookupRepository.GetWageTypes());
            EmployeeStatuses = new ObservableCollection<EmployeeStatus>(_lookupRepository.GetEmployeeStatuses());
            Items = new ObservableCollection<Employee>(_repository.GetAll());
            SelectedItem = Items.FirstOrDefault(x => x.EmployeeId == selectedId);
            if (SelectedItem == null)
            {
                CreateNew();
            }
        }

        private void CreateNew()
        {
            SelectedItem = new Employee
            {
                EmployeeNumber = string.Empty,
                FullName = string.Empty,
                PositionTitle = string.Empty,
                DepartmentId = Departments.FirstOrDefault() != null ? Departments.First().DepartmentId : 0,
                WageTypeId = WageTypes.FirstOrDefault() != null ? WageTypes.First().WageTypeId : 0,
                HourlyRate = 0,
                SalaryAmount = 0,
                EmployeeStatusId = EmployeeStatuses.FirstOrDefault() != null ? EmployeeStatuses.First().EmployeeStatusId : 0,
                HireDate = DateTime.Today
            };
        }

        private void Save()
        {
            if (SelectedItem == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(SelectedItem.EmployeeNumber) ||
                string.IsNullOrWhiteSpace(SelectedItem.FullName) ||
                SelectedItem.DepartmentId <= 0 ||
                SelectedItem.WageTypeId <= 0 ||
                SelectedItem.EmployeeStatusId <= 0)
            {
                MessageBox.Show("Заполните табельный номер, ФИО, отдел, тип оплаты и статус.", "Сотрудники", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var id = _repository.Save(SelectedItem);
                Refresh();
                SelectedItem = Items.FirstOrDefault(x => x.EmployeeId == id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Сотрудники", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete()
        {
            if (SelectedItem == null || SelectedItem.EmployeeId == 0)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранную запись?", "Сотрудники", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _repository.Delete(SelectedItem.EmployeeId);
                Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Сотрудники", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
