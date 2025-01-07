// Services/ExportService.cs
using OfficeOpenXml;
using CsvHelper;
using System.IO;
using System.Globalization;
using WpfApp3.Data;

namespace WpfApp3.Services
{
    public class ExportService
    {
        private readonly AdminHotelDbContext _context;

        public ExportService(AdminHotelDbContext context)
        {
            _context = context;
        }

        public void ExportToExcel(string filePath)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                // Customers worksheet
                var customersSheet = package.Workbook.Worksheets.Add("Clients");
                var customers = _context.Clients.ToList();
                customersSheet.Cells["A1"].LoadFromCollection(customers, true);



                // Save the file
                FileInfo excelFile = new FileInfo(filePath);
                package.SaveAs(excelFile);
            }
        }

        // Méthode pour exporter les Employés
        public void ExportEmployeesToExcel(string filePath)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                // Employes worksheet
                var employeesSheet = package.Workbook.Worksheets.Add("Employes");
                var employees = _context.Employes.ToList();
                employeesSheet.Cells["A1"].LoadFromCollection(employees, true);

                // Save the file
                FileInfo excelFile = new FileInfo(filePath);
                package.SaveAs(excelFile);
            }
        }

        public void ExportToCsv<T>(string filePath, IEnumerable<T> data)
        {
            using (var writer = new StreamWriter(filePath))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteRecords(data);
            }
        }
    }
}