using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WpfApp3.Data;

namespace WpfApp3
{
    internal class DatabaseConnectionTester
    {
        // Méthode pour tester la connexion à la base de données
        public void TestDatabaseConnection()
        {
            try
            {
                // Crée un nouveau contexte de la base de données
                using (var context = new AdminHotelDbContext())
                {
                    // Vérifie si la connexion à la base de données fonctionne
                    if (context.Database.CanConnect())
                    {
                        MessageBox.Show("Connexion à la base de données réussie !");
                    }
                    else
                    {
                        MessageBox.Show("Impossible de se connecter à la base de données.");
                    }
                }
            }
            catch (Exception ex)
            {
                // En cas d'erreur, affiche le message d'erreur
                MessageBox.Show($"Erreur de connexion : {ex.Message}", "Erreur de connexion");
            }
        }

        // Méthode pour tester la récupération des données
        public void TestDataLoading()
        {
            try
            {
                using (var context = new AdminHotelDbContext())
                {
                    // Essaye de récupérer le premier client de la base de données
                    var firstClient = context.Clients.FirstOrDefault(); // Récupère le premier client
                    if (firstClient != null)
                    {
                        MessageBox.Show($"Connexion réussie ! Premier client trouvé : {firstClient.Nom} {firstClient.Prenom}");
                    }
                    else
                    {
                        MessageBox.Show("Aucun client trouvé dans la base de données.");
                    }
                }
            }
            catch (Exception ex)
            {
                // En cas d'erreur, affiche le message d'erreur
                MessageBox.Show($"Erreur lors du chargement des données : {ex.Message}", "Erreur de données");
            }
        }
    }
}

