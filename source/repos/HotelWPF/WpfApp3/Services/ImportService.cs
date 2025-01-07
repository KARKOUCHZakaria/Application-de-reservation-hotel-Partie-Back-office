using OfficeOpenXml;
using CsvHelper;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using WpfApp3.Data;
using WpfApp3.Models;
using System.Windows;
using CsvHelper.Configuration;
namespace WpfApp3.Services
{
    public class ImportService
    {
        private readonly AdminHotelDbContext _context;

        public ImportService(AdminHotelDbContext context)
        {
            _context = context;
        }

        // Importation des clients depuis un fichier Excel
        public void ImportFromExcel(string filePath)
        {
            try
            {
                // Configurer le contexte de licence pour EPPlus
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
                    var worksheet = package.Workbook.Worksheets[0];
                    var rowCount = worksheet.Dimension.Rows;

                    // Boucle pour lire les données depuis Excel
                    for (int row = 2; row <= rowCount; row++) // Assuming row 1 is headers
                    {
                        var nom = worksheet.Cells[row, 1].Text;
                        var prenom = worksheet.Cells[row, 2].Text;
                        var tel = worksheet.Cells[row, 3].Text;
                        var mail = worksheet.Cells[row, 4].Text;
                        var mdps = worksheet.Cells[row, 5].Text;
                        var verifiedEmailText = worksheet.Cells[row, 6].Text;

                        // Validation basique des données (éviter les valeurs nulles)
                        if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom))
                        {
                            continue; // Ignorer les lignes avec des données manquantes
                        }

                        var client = new Client
                        {
                            Nom = nom,
                            Prenom = prenom,
                            Tel = tel,
                            Mail = mail,
                            Mdps = mdps,
                            VerifiedEmail = bool.TryParse(verifiedEmailText, out bool verifiedEmail) ? verifiedEmail : false
                        };

                        // Ajouter à la base de données
                        _context.Clients.Add(client);
                    }

                    _context.SaveChanges();
                    MessageBox.Show("Importation depuis Excel réussie !", "Succès");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'importation Excel : {ex.Message}", "Erreur");
            }
        }

        // Importation des clients depuis un fichier CSV
        public void ImportFromCsv(string filePath)
        {
            try
            {
                using (var reader = new StreamReader(filePath))
                using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    // Si vous voulez gérer d'autres paramètres comme le séparateur, vous pouvez les ajouter ici
                    Delimiter = ",",
                    HasHeaderRecord = true // Si votre CSV a une ligne d'en-tête
                }))
                {
                    // Utiliser le mappage personnalisé
                    csv.Context.RegisterClassMap<ClientMap>();

                    // Lire les enregistrements depuis le fichier CSV
                    var records = csv.GetRecords<Client>().ToList();

                    // Validation basique pour éviter les doublons
                    foreach (var record in records)
                    {
                        if (string.IsNullOrWhiteSpace(record.Nom) || string.IsNullOrWhiteSpace(record.Prenom))
                        {
                            continue; // Ignorer les enregistrements invalides
                        }

                        _context.Clients.Add(record);
                    }

                    _context.SaveChanges();
                    MessageBox.Show("Importation depuis CSV réussie !", "Succès");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'importation CSV : {ex.Message}", "Erreur");
            }
        }

    }
}