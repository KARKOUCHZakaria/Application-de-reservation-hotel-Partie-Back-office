

using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using WpfApp3.Data;
using WpfApp3.Models;
using BCrypt.Net;

namespace WpfApp3
{
    public partial class App : Application
    {
        public App()
        {
            this.Startup += OnStartup;

        }

        private async void OnStartup(object sender, StartupEventArgs e)
        {
            // Assurez-vous que la base de données est initialisée
            using (var context = new AdminHotelDbContext())
            {
                // Vérifiez si la table Admins est vide et insérez un administrateur par défaut
                if (!context.Admins.Any())
                {
                    // Création d'un utilisateur administrateur par défaut
                    var defaultAdmin = new Admin
                    {
                        Nom = "admin", // Nom de l'utilisateur
                        Mail = "admin@egmail.com", // Email de l'utilisateur
                        Mdps = BCrypt.Net.BCrypt.HashPassword("admin123") // Mot de passe haché
                    };

                    // Ajouter l'administrateur par défaut à la table Admins
                    context.Admins.Add(defaultAdmin);

                    // Sauvegarder les modifications dans la base de données de manière asynchrone
                    await context.SaveChangesAsync();
                }
            }
        }

    }
}