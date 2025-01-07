using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using WpfApp3.Services;
using WpfApp3.Data;
using WpfApp3.Helpers;
using WpfApp3.Models;
using Microsoft.Win32;
using WpfApp3.Views;

namespace WpfApp3.ViewModels
{
    public class EmployesViewModel : BaseViewModel
    {
        private readonly AdminHotelDbContext _context;
        private readonly ExportService _exportService;
        private ObservableCollection<Employe> _employees;
        private Employe _selectedEmployee;
        private string _searchByMatricule;
        private bool _isAscending;

        public ObservableCollection<Employe> Employees
        {
            get => _employees;
            set => SetProperty(ref _employees, value);
        }

        public string SearchByMatricule
        {
            get => _searchByMatricule;
            set => SetProperty(ref _searchByMatricule, value);
        }

        public Employe SelectedEmployee
        {
            get => _selectedEmployee;
            set => SetProperty(ref _selectedEmployee, value);
        }

        public bool IsAscending
        {
            get => _isAscending;
            set
            {
                if (SetProperty(ref _isAscending, value))
                {
                    SortEmployees();
                }
            }
        }

        public ICommand SearchCommand { get; }
        public ICommand ResetCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ExportToExcelCommand { get; }
        public ICommand ExportToCsvCommand { get; }
        public ICommand SortCommand { get; }

        public EmployesViewModel()
        {
            _context = new AdminHotelDbContext();
            _exportService = new ExportService(_context);
            LoadEmployees();

            SearchCommand = new RelayCommand(SearchEmployees);
            ResetCommand = new RelayCommand(ResetSearch);
            AddCommand = new RelayCommand(AddEmployee);
            EditCommand = new RelayCommand(EditEmployee, () => SelectedEmployee != null);
            DeleteCommand = new RelayCommand(DeleteEmployee, () => SelectedEmployee != null);
            ExportToExcelCommand = new RelayCommand(ExportEmployeesToExcel);
            ExportToCsvCommand = new RelayCommand(ExportToCsv);
            SortCommand = new RelayCommand(SortEmployees);
        }

        private void LoadEmployees()
        {
            var list = _context.Employes.ToList();
            Employees = new ObservableCollection<Employe>(list);
        }

        private void AddEmployee()
        {
            var employeeWindow = new AddEditEmployeWindow();
            if (employeeWindow.ShowDialog() == true)
            {
                _context.Employes.Add(employeeWindow.Employe);
                _context.SaveChanges();
                LoadEmployees();
            }
        }

        private void EditEmployee()
        {
            var employeeWindow = new AddEditEmployeWindow(SelectedEmployee);
            if (employeeWindow.ShowDialog() == true)
            {
                _context.SaveChanges();
                LoadEmployees();
            }
        }

        private void SearchEmployees()
        {
            var list = _context.Employes
                .Where(e => e.Matricule.Contains(SearchByMatricule))
                .ToList();
            Employees = new ObservableCollection<Employe>(list);
        }

        private void ResetSearch()
        {
            SearchByMatricule = string.Empty;
            LoadEmployees();
        }

        private void DeleteEmployee()
        {
            if (MessageBox.Show("Are you sure you want to delete this employee?",
                "Confirmation", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Employes.Remove(SelectedEmployee);
                _context.SaveChanges();
                LoadEmployees();
            }
        }

        private void SortEmployees()
        {
            if (Employees == null || !Employees.Any()) return;

            var sortedList = IsAscending
                ? Employees.OrderBy(e => e.DateAmbauche).ToList()
                : Employees.OrderByDescending(e => e.DateAmbauche).ToList();

            Employees = new ObservableCollection<Employe>(sortedList);
        }

        private void ExportEmployeesToExcel()
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _exportService.ExportEmployeesToExcel(dialog.FileName);
                    MessageBox.Show("Export completed successfully!", "Success");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error during export: {ex.Message}", "Error");
                }
            }
        }

        private void ExportToCsv()
        {
            var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                DefaultExt = "csv"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _exportService.ExportToCsv(dialog.FileName, Employees);
                    MessageBox.Show("Export completed successfully!", "Success");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error during export: {ex.Message}", "Error");
                }
            }
        }
    }
}
