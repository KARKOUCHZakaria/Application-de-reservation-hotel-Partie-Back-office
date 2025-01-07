using HotelApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static HotelApi.Models.Chambre;
using System.Data.SqlClient;
using System.ComponentModel;
using System.DirectoryServices.ActiveDirectory;
using System.Reflection;
using System.Security.AccessControl;
using Microsoft.IdentityModel.Tokens;
namespace HotelApi.pages
{
    /// <summary>
    /// Interaction logic for TypeChambrePage.xaml
    /// </summary>
    public partial class TypeChambrePage : Page
    {
        public TypeChambrePage()
        {
            InitializeComponent();
            afficher();
        }
        public void afficher()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the database connection
                    cn.Open();

                    // Correct SQL query with necessary fields
                    SqlCommand cmd = new SqlCommand(
                        "SELECT * from TypeChambres", cn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<TypeChambre> types = new List<TypeChambre>();

                        while (reader.Read())
                        {
                            types.Add(new TypeChambre
                            {


                                id =Convert.ToInt32( reader["Id"]),
                                nomType = reader["NomType"]?.ToString(),
                                description = reader["Description"]?.ToString(),

                                tarif = Convert.ToDouble(reader["Tarif"]) // Adjust if this should be a string


                            });
                        }

                        // Bind the list to the grid
                        TypegridList.ItemsSource = types;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        private void UpdatePopup_Click(object sender, RoutedEventArgs e)
        {

            var selectedtype= TypegridList.SelectedItem as TypeChambre;

            if (selectedtype != null)
            {
                TypeNameTextBox.Text = selectedtype.nomType;
                DescriptionTextBox.Text = selectedtype.description;
                TarifTextBox.Text = selectedtype.tarif.ToString();
          

                PopupForm.IsOpen = true;
            }
            
        }

   

        private void DeletePopup_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Check if a room is selected in the list
                var selectedtype = TypegridList.SelectedItem as TypeChambre;
                if (selectedtype == null)
                {
                    MessageBox.Show("Please select a room to delete.");
                    return;
                }

                // Ask for confirmation before deleting
                var result = MessageBox.Show(
                    "Are you sure you want to delete this type?",
                    "Confirm Deletion",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.No)
                {
                    // If the user chooses "No," exit the delete process
                    return;
                }

                // Connect to the database and manage resources
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    cn.Open();

                    // SQL command to delete the room from the database
                    string query = @"DELETE FROM TypeChambres WHERE id = @id";

                    SqlCommand cmd = new SqlCommand(query, cn);

                    // Add the parameter to the SQL command
                    cmd.Parameters.AddWithValue("@id", selectedtype.id);

                    // Execute the delete command
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("type deleted successfully!");

                        // Refresh the room list after deletion
                        afficher();
                    }
                    else
                    {
                        MessageBox.Show("No rows were deleted. Please try again.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Vérifiez si une chambre est sélectionnée dans la liste
                var selectedType = TypegridList.SelectedItem as TypeChambre;
                if (selectedType == null)
                {
                    MessageBox.Show("Please select a room to update.");
                    return;
                }

                // Récupérer les valeurs des champs dans le popup
                
                string TypeName = TypeNameTextBox.Text;
                string newDescription = DescriptionTextBox.Text;
                double tarif = Convert.ToInt32(TarifTextBox.Text);

               
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    cn.Open();
    


                    // Commande SQL pour mettre à jour la chambre dans la base de données
                    string query = @"UPDATE TypeChambres 
                             SET NomType = @NomType, 
                                 Description = @Description, 
                                 Tarif = @Tarif 
                             WHERE id = @id";

                    SqlCommand cmd = new SqlCommand(query, cn);

                    // Ajouter les paramètres à la commande SQL
                    cmd.Parameters.AddWithValue("@NomType", TypeName);
                    cmd.Parameters.AddWithValue("@Description", newDescription);
                    cmd.Parameters.AddWithValue("@Tarif", (float)tarif);


                    cmd.Parameters.AddWithValue("@id", selectedType.id);

                    // Exécuter la commande de mise à jour
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Type details updated successfully!");

                        // Fermer le popup après la mise à jour
                        PopupForm.IsOpen = false;

                        afficher();
                    }
                    else
                    {
                        MessageBox.Show("No rows were updated. Please try again.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void CancelPopup_Click(object sender, RoutedEventArgs e)
        {
            // Close the popup without making changes
            PopupForm.IsOpen = false;
            PopupForm1.IsOpen = false;
        }

        private void AjouterChambre_Click(object sender, RoutedEventArgs e)
        {
            PopupForm1.IsOpen= true;
        }
        private void AjouterButton_Click (object sender, RoutedEventArgs e)
        {

            try
            {
               
                string TypeName = TypeNameTextBox1.Text;
                string newDescription = DescriptionTextBox1.Text;
                double tarif = Convert.ToInt32(TarifTextBox1.Text);
         
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    
                    cn.Open();

                   
                    string query = @"
                INSERT INTO TypeChambres (NomType, Description, Tarif) 
                VALUES ( @NomType, @Description, @Tarif )";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        // Add parameters
                        cmd.Parameters.AddWithValue("@NomType", TypeName);
                        cmd.Parameters.AddWithValue("@Description", newDescription);
                        cmd.Parameters.AddWithValue("@Tarif",(float)tarif);
                     

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            PopupForm1.IsOpen = false;
                            MessageBox.Show("Type ajoutée avec succès !");

                            // Close the popup


                            // Refresh the room list
                            afficher();
                        }
                    }
                }
                
            }
            catch (FormatException)
            {
                PopupForm1.IsOpen = false;

                MessageBox.Show("Veuillez vérifier les valeurs saisies. Les champs numériques doivent contenir des nombres valides.");
            }
            catch (Exception ex)

            {

                PopupForm1.IsOpen = false;
                MessageBox.Show("Erreur : " + ex.Message);
            }

        }
    
        private void comboBoxFiltre_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            /*if (comboBoxSortAndFilter.SelectedItem != null)
            {
                string selectedFilter = comboBoxSortAndFilter.SelectedItem.ToString();

                if (selectedFilter == "Choisir")
                {
                    afficher();
                    return;
                }

                switch (selectedFilter)
                {
                    case "Numéro croissant":
                        afficherParNumero("asc");
                        break;

                    case "Numéro décroissant":

                        afficherParNumero("desc");
                        break;
                    case "capacité croissant":
                        afficherParCapacite("asc");
                        break;
                    case "capacité decroissant":
                        afficherParCapacite("desc");
                        break;
                    default:
                        // Clear the grid if the filter is not recognized
                        gridList.ItemsSource = null;
                        MessageBox.Show("Veuillez choisir un filtre valide.");
                        break;
                }
            }*/
        }

        private void afficherPartarif(String descasc)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the database connection
                    cn.Open();
                    string orderClause = (descasc.ToUpper() == "ASC") ? "ASC" : "DESC";
                    string query = $"SELECT * FROM TypeChambres order by Tarif {orderClause} ";

                    SqlCommand cmd = new SqlCommand(query, cn);
                    // Correct SQL query with necessary fields
               

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<TypeChambre> types = new List<TypeChambre>();

                        while (reader.Read())
                        {
                            types.Add(new TypeChambre
                            {


                                nomType = reader["NomType"]?.ToString(),
                                description = reader["Description"]?.ToString(),

                                tarif = Convert.ToDouble(reader["Tarif"]) // Adjust if this should be a string


                            });
                        }

                        // Bind the list to the grid
                        TypegridList.ItemsSource = types;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        private void TarifCroissantbtn_Checked(object sender, RoutedEventArgs e)
        {
            afficherPartarif("asc");
        }

        private void tarifDecroissantbtn_Checked(object sender, RoutedEventArgs e)
        {
            afficherPartarif("desc");

        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try { 
            using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
            {
                cn.Open();
                    string name= searchtxt.Text.Trim();

                    string query = "SELECT * FROM TypeChambres WHERE NomType LIKE @name";
                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@name", "%" + name + "%");

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    List<TypeChambre> types = new List<TypeChambre>();

                    while (reader.Read())
                    {
                        types.Add(new TypeChambre
                        {


                            nomType = reader["NomType"]?.ToString(),
                            description = reader["Description"]?.ToString(),

                            tarif = Convert.ToDouble(reader["Tarif"]) // Adjust if this should be a string


                        });
                    }

                    // Bind the list to the grid
                    TypegridList.ItemsSource = types;
                }
            }
        }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
          }

    }
}
