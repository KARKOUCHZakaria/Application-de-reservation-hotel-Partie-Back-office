using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows;
using WpfApp3.Data;
using WpfApp3.Helpers;
using WpfApp3.Models;
using WpfApp3.Services;

public class ClientsViewModel : BaseViewModel
{
    private readonly AdminHotelDbContext _context;
    private readonly ExportService _exportService;
    private readonly ImportService _importService;
    private ObservableCollection<Client> _customers;
    private Client _selectedCustomer;

    public ObservableCollection<Client> Clients
    {
        get => _customers;
        set => SetProperty(ref _customers, value);
    }

    public Client SelectedCustomer
    {
        get => _selectedCustomer;
        set => SetProperty(ref _selectedCustomer, value);
    }

    public ICommand DeleteCommand { get; }
    public ICommand ExportToExcelCommand { get; }
    public ICommand ExportToCsvCommand { get; }
    public ICommand ImportFromExcelCommand { get; }
    public ICommand ImportFromCsvCommand { get; }

    public ClientsViewModel()
    {
        _context = new AdminHotelDbContext();
        _exportService = new ExportService(_context);
        _importService = new ImportService(_context);
        LoadCustomers();

        DeleteCommand = new RelayCommand(DeleteCustomer, () => SelectedCustomer != null);
        ExportToExcelCommand = new RelayCommand(ExportToExcel);
        ExportToCsvCommand = new RelayCommand(ExportToCsv);
        ImportFromExcelCommand = new RelayCommand(ImportFromExcel);
        ImportFromCsvCommand = new RelayCommand(ImportFromCsv);
    }

    private void LoadCustomers()
    {
        var list = _context.Clients.ToList();
        Clients = new ObservableCollection<Client>(list);
    }

    private void DeleteCustomer()
    {
        if (MessageBox.Show("Are you sure you want to delete this customer?",
            "Confirmation", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
        {
            _context.Clients.Remove(SelectedCustomer);
            _context.SaveChanges();
            LoadCustomers(); // Recharger les clients après suppression
        }
    }

    private void ExportToExcel()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Excel files (.xlsx)|.xlsx",
            DefaultExt = "xlsx"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                _exportService.ExportToExcel(dialog.FileName);
                MessageBox.Show("Export completed successfully!", "Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during export: {ex.Message}\nPlease check the file path and try again.", "Error");
            }
        }
    }

    private void ExportToCsv()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "CSV files (.csv)|.csv",
            DefaultExt = "csv"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                _exportService.ExportToCsv(dialog.FileName, Clients);
                MessageBox.Show("Export completed successfully!", "Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during export: {ex.Message}\nPlease check the file path and try again.", "Error");
            }
        }
    }

    // Importation depuis Excel
    private void ImportFromExcel()
    {
        var dialog = new OpenFileDialog
        {
            Filter = "Excel files (.xlsx)|.xlsx",
            DefaultExt = "xlsx"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                _importService.ImportFromExcel(dialog.FileName);
                MessageBox.Show("Import completed successfully!", "Success");
                LoadCustomers(); // Recharger les clients après importation
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during import: {ex.Message}\nPlease ensure the file format is correct and try again.", "Error");
            }
        }
    }

    // Importation depuis CSV
    private void ImportFromCsv()
    {
        var dialog = new OpenFileDialog
        {
            Filter = "CSV files (.csv)|.csv",
            DefaultExt = "csv"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                _importService.ImportFromCsv(dialog.FileName);
                MessageBox.Show("Import completed successfully!", "Success");
                LoadCustomers(); // Recharger les clients après importation
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during import: {ex.Message}\nPlease ensure the file format is correct and try again.", "Error");
            }
        }
    }
}