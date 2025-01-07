using System;
using System.Windows;
using WpfApp3.Models;

namespace WpfApp3.Views
{
    public partial class AddEditEmployeWindow : Window
    {
        public Employe Employe { get; set; }

        public AddEditEmployeWindow(Employe employe = null)
        {
            InitializeComponent();
            Employe = employe ?? new Employe();
            DataContext = Employe;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Employe.Prenom) ||
                string.IsNullOrWhiteSpace(Employe.Nom))
            {
                MessageBox.Show("Le nom et le prénom sont obligatoires.");
                return;
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}