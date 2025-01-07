using HotelApi;
using System;
using System.Windows;
using WpfApp3.Data;
using WpfApp3.ViewModels;
using WpfApp3.Views;

namespace WpfApp3.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();

            try
            {
                // Initialisation du ViewModel
                var viewModel = new LoginViewModel(new AdminHotelDbContext())
                {
                    OnLoginSuccess = () =>
                    {
                        // Action à exécuter lors de la réussite de la connexion
                        var mainWindow = new Window1();
                        mainWindow.Show();
                        this.Close(); // Fermer la fenêtre de connexion
                    }
                };

                this.DataContext = viewModel;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Une erreur est survenue lors de l'initialisation de la connexion. Veuillez réessayer.");
                // Loguer l'exception ou l'afficher pour plus de détails
                MessageBox.Show(ex.Message);
            }



        }
        void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            // Accéder à votre ViewModel et mettre à jour la propriété Mdps
            var viewModel = (LoginViewModel)DataContext;
            viewModel.Mdps = PasswordBox.Password;
        }
    }
}
