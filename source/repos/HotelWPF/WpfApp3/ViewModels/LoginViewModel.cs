using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using BCrypt.Net;
using WpfApp3.Data;
using WpfApp3.Helpers;
using WpfApp3.Views;

namespace WpfApp3.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AdminHotelDbContext _context;
        private string _nom;
        private string _mdps;

        // Propriétés liées aux champs de saisie
        public string Nom
        {
            get => _nom;
            set => SetProperty(ref _nom, value);
        }

        public string Mdps
        {
            get => _mdps;
            set => SetProperty(ref _mdps, value);
        }

        public ICommand LoginCommand { get; }

        // Action pour notifier la vue que la connexion a réussi
        public Action OnLoginSuccess { get; set; }

        public LoginViewModel(AdminHotelDbContext context)
        {
            _context = context;
            LoginCommand = new RelayCommand(ExecuteLogin);
        }

        private void ExecuteLogin()
        {
            try
            {
                // Vérification si les champs sont vides
                if (string.IsNullOrEmpty(Nom) || string.IsNullOrEmpty(Mdps))
                {
                    MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Recherche de l'utilisateur par nom (ou mail si c'est un e-mail) de manière insensible à la casse
                var user = _context.Admins
                    .FirstOrDefault(u => u.Nom.ToLower() == Nom.ToLower() || u.Mail.ToLower() == Nom.ToLower());

                // Vérification si l'utilisateur existe
                if (user != null)
                {
                    // Vérification du mot de passe haché
                    if (BCrypt.Net.BCrypt.Verify(Mdps, user.Mdps))
                    {
                        // Réinitialiser les erreurs si la connexion est réussie
                        MessageBox.Show("Connexion réussie!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Appeler l'action de succès de la connexion
                        OnLoginSuccess?.Invoke();
                    }
                    else
                    {
                        // Mot de passe incorrect
                        MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    // Si l'utilisateur n'existe pas dans la base de données
                    MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                // Gestion d'exception avec un message d'erreur plus détaillé
                MessageBox.Show($"Une erreur est survenue lors de la tentative de connexion : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
