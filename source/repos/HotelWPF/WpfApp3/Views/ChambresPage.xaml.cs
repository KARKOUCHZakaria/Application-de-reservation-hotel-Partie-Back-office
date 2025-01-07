using HotelApi.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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
using WpfApp3.Models.enums;


namespace HotelApi.pages
{
    public partial class ChambresPage : Page
    {

        public ChambresPage()
        {
            InitializeComponent();
            afficher();
            loadcomboboxFiltre();
        }
        public TypeChambre typeById(int id)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the database connection
                    cn.Open();

                    // Correct SQL query with necessary fields
                    SqlCommand cmd = new SqlCommand("SELECT * FROM TypeChambres WHERE id = @id", cn);
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new TypeChambre
                            {
                                id = Convert.ToInt32(reader["id"]),
                                nomType = reader["NomType"]?.ToString(),
                                description = reader["Description"]?.ToString(),
                                tarif = Convert.ToDouble(reader["Tarif"])
                            };
                        }
                    }
                }

                // Return null if no record is found
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
                return null; // Return null in case of an error
            }
        }
        public List<TypeChambre> typeByname(string name)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    cn.Open();
                    List<TypeChambre> types = new List<TypeChambre>();

                    string query = "SELECT * FROM TypeChambres WHERE NomType LIKE @name";
                    SqlCommand cmd = new SqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("@name", "%" + name + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            types.Add(new TypeChambre
                            {
                                id = Convert.ToInt32(reader["Id"]), // Assuming there's an ID column
                                nomType = reader["NomType"]?.ToString(),
                                description = reader["Description"]?.ToString(),
                                tarif = Convert.ToDouble(reader["Tarif"]),
                            });
                        }
                    }

                    return types;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
                return new List<TypeChambre>(); // Retourne une liste vide en cas d'erreur
            }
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
                        "SELECT * from Chambres", cn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<Chambre> chambres = new List<Chambre>();

                        while (reader.Read())
                        {
                            chambres.Add(new Chambre
                            {

                                numChambre = Convert.ToInt32(reader["NumChambre"]),
                                nomChambre = reader["NomChambre"]?.ToString(),
                                description = reader["Description"]?.ToString(),
                                imageChambre1 = reader["imageChambre1"]?.ToString(),
                                imageChambre2 = reader["imageChambre2"]?.ToString(),
                                imageChambre3 = reader["imageChambre3"]?.ToString(),
                                Capacité  = Convert.ToInt32(reader["capacité"]),
                                type = typeById(Convert.ToInt32(reader["TypeId"])), // Adjust if this should be a string
                                statut = (StatutChambre)Enum.Parse(typeof(StatutChambre), reader["statut"].ToString())


                                 });
                        }

                        // Bind the list to the grid
                        gridList.ItemsSource = chambres;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        public void afficherParNumero(string descAsc)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the database connection
                    cn.Open();
                    string orderClause = (descAsc.ToUpper() == "ASC") ? "ASC" : "DESC";
                    string query = $"SELECT * FROM Chambres order by NumChambre {orderClause} ";

                    SqlCommand cmd = new SqlCommand(query, cn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<Chambre> chambres = new List<Chambre>();

                        while (reader.Read())
                        {
                            chambres.Add(new Chambre
                            {
                                numChambre = Convert.ToInt32(reader["NumChambre"]),
                                nomChambre = reader["NomChambre"]?.ToString(),
                                description = reader["Description"]?.ToString(),
                                imageChambre1 = reader["imageChambre1"]?.ToString(),
                                imageChambre2 = reader["imageChambre2"]?.ToString(),
                                imageChambre3 = reader["imageChambre3"]?.ToString(),
                                Capacité  = Convert.ToInt32(reader["capacité"]),
                                type = typeById(Convert.ToInt32(reader["TypeId"])), // Adjust if this should be a string
                                statut = (StatutChambre)Enum.Parse(typeof(StatutChambre), reader["statut"].ToString())
                            });
                        }

                        gridList.ItemsSource = chambres;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }

        }
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                string searchTerm = searchetxt.Text.Trim();
                List<TypeChambre> types = typeByname(searchTerm);

                if (types.Count == 0)
                {
                    gridList.ItemsSource = null; // Efface la liste si aucun résultat
                    return;
                }

                List<Chambre> chambres = new List<Chambre>();

                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    cn.Open();

                    string query = "SELECT * FROM Chambres WHERE TypeId = @id";
                    foreach (TypeChambre t in types)
                    {
                        SqlCommand cmd = new SqlCommand(query, cn);
                        cmd.Parameters.AddWithValue("@id", t.id);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                chambres.Add(new Chambre
                                {
                                    numChambre = Convert.ToInt32(reader["NumChambre"]),
                                    nomChambre = reader["NomChambre"]?.ToString(),
                                    description = reader["Description"]?.ToString(),
                                    imageChambre1 = reader["imageChambre1"]?.ToString(),
                                    imageChambre2 = reader["imageChambre2"]?.ToString(),
                                    imageChambre3 = reader["imageChambre3"]?.ToString(),
                                    Capacité  = Convert.ToInt32(reader["capacité"]),
                                    type = typeById(Convert.ToInt32(reader["TypeId"])),
                                    statut = (StatutChambre)Enum.Parse(typeof(StatutChambre), reader["statut"].ToString())
                                });
                            }
                        }
                    }

                    gridList.ItemsSource = chambres; // Mise à jour de la source de données
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        public void afficherParCapacité (string descAsc)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the database connection
                    cn.Open();

                    // Vérifiez que la valeur de descAsc est sécurisée
                    string orderClause = (descAsc.ToUpper() == "ASC") ? "ASC" : "DESC";
                    string query = $"SELECT * FROM Chambres ORDER BY capacité {orderClause}";

                    SqlCommand cmd = new SqlCommand(query, cn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<Chambre> chambres = new List<Chambre>();

                        while (reader.Read())
                        {
                            chambres.Add(new Chambre
                            {
                                numChambre = Convert.ToInt32(reader["NumChambre"]),
                                nomChambre = reader["NomChambre"]?.ToString(),
                                description = reader["Description"]?.ToString(),
                                imageChambre1 = reader["imageChambre1"]?.ToString(),
                                imageChambre2 = reader["imageChambre2"]?.ToString(),
                                imageChambre3 = reader["imageChambre3"]?.ToString(),
                                Capacité  = Convert.ToInt32(reader["capacité"]),
                                type = typeById(Convert.ToInt32(reader["TypeId"])), // Adjust if this should be a string
                                statut = (StatutChambre)Enum.Parse(typeof(StatutChambre), reader["statut"].ToString())
                            });
                        }

                        gridList.ItemsSource = chambres;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        public void afficherParStatut(int descAsc)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the database connection
                    cn.Open();

                    // Vérifiez que la valeur de descAsc est sécurisée
                    int orderClause = (descAsc == 0) ? 0 : 1;
                    string query = $"SELECT * FROM Chambres where statut={orderClause}";

                    SqlCommand cmd = new SqlCommand(query, cn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<Chambre> chambres = new List<Chambre>();

                        while (reader.Read())
                        {
                            chambres.Add(new Chambre
                            {
                                numChambre = Convert.ToInt32(reader["NumChambre"]),
                                nomChambre = reader["NomChambre"]?.ToString(),
                                description = reader["Description"]?.ToString(),
                                imageChambre1 = reader["imageChambre1"]?.ToString(),
                                imageChambre2 = reader["imageChambre2"]?.ToString(),
                                imageChambre3 = reader["imageChambre3"]?.ToString(),
                                Capacité  = Convert.ToInt32(reader["capacité"]),
                                type = typeById(Convert.ToInt32(reader["TypeId"])), // Adjust if this should be a string
                                statut = (StatutChambre)Enum.Parse(typeof(StatutChambre), reader["statut"].ToString())
                            });
                        }

                        gridList.ItemsSource = chambres;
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
            var selectedRoom = gridList.SelectedItem as Chambre;

            if (selectedRoom != null)
            {
                loadComboboxpopUpForm();
                RoomnumberTextBox.Text = selectedRoom.numChambre.ToString();
                RoomNameTextBox.Text = selectedRoom.nomChambre;
                DescriptionTextBox.Text = selectedRoom.description;
                CapacityTextBox.Text = selectedRoom.Capacité .ToString();
                TypeComboBox.SelectedValue = selectedRoom.type.id; // Match the type ID
                StatusTextBox.Text = ((StatutChambre)Enum.Parse(typeof(StatutChambre), selectedRoom.statut.ToString())).ToString();
                ImagePreview1.Source = new BitmapImage(new Uri(selectedRoom.imageChambre1));
                ImagePreview2.Source = new BitmapImage(new Uri(selectedRoom.imageChambre2));
                ImagePreview3.Source = new BitmapImage(new Uri(selectedRoom.imageChambre3));

                PopupForm.IsOpen = true;

            }
            
        }



        private void DeletePopup_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Check if a room is selected in the list
                var selectedRoom = gridList.SelectedItem as Chambre;
                if (selectedRoom == null)
                {
                    MessageBox.Show("Please select a room to delete.");
                    return;
                }

                // Ask for confirmation before deleting
                var result = MessageBox.Show(
                    "Are you sure you want to delete this room?",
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
                    string query = @"DELETE FROM Chambres WHERE NumChambre = @NumChambre";

                    SqlCommand cmd = new SqlCommand(query, cn);

                    // Add the parameter to the SQL command
                    cmd.Parameters.AddWithValue("@NumChambre", selectedRoom.numChambre);

                    // Execute the delete command
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Room deleted successfully!");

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
                // Check if a room is selected
                var selectedRoom = gridList.SelectedItem as Chambre;
                if (selectedRoom == null)
                {
                    MessageBox.Show("Please select a room to update.");
                    return;
                }

                // Initialize an error message collector
                string validationErrors = "";

                // Retrieve values from the popup form
                string newRoomName = RoomNameTextBox.Text.Trim();
                string newDescription = DescriptionTextBox.Text.Trim();
                int newCapacity;
                int newTypeId = -1;
                int newStatus = -1;

                // Validate Room Name
                if (string.IsNullOrWhiteSpace(newRoomName))
                {
                    validationErrors += "- Room name cannot be empty.\n";
                }

                // Validate Description
                if (string.IsNullOrWhiteSpace(newDescription))
                {
                    validationErrors += "- Description cannot be empty.\n";
                }

                // Validate Capacity
                if (!int.TryParse(CapacityTextBox.Text, out newCapacity) || newCapacity <= 0)
                {
                    validationErrors += "- Please enter a valid capacity (positive number).\n";
                }

                // Validate Type
                if (TypeComboBox.SelectedValue == null)
                {
                    validationErrors += "- Please select a room type.\n";
                }
                else
                {
                    newTypeId = (int)TypeComboBox.SelectedValue;
                }

                // Validate Status
                if (StatusTextBox.Text == "Vide")
                {
                    newStatus = 0;
                }
                else if (StatusTextBox.Text == "nonDisponible")
                {
                    newStatus = 1;
                }
                else
                {
                    validationErrors += "- Please select a valid status (Vide or nonDisponible).\n";
                }

                // Validate Images
                string newImage1 = ImagePreview1.Source?.ToString()?.Remove(0, 8) ?? string.Empty;
                string newImage2 = ImagePreview2.Source?.ToString()?.Remove(0, 8) ?? string.Empty;
                string newImage3 = ImagePreview3.Source?.ToString()?.Remove(0, 8) ?? string.Empty;

                // Display validation errors, if any
                if (!string.IsNullOrEmpty(validationErrors))
                {
                    MessageBox.Show("Please fix the following errors before updating:\n" + validationErrors, "Validation Errors", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Ask for confirmation
                var result = MessageBox.Show("Are you sure you want to update this room?", "Confirm Update", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.No)
                {
                    // If the user chooses "No," exit the update process
                    return;
                }

                // Proceed with the update
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    cn.Open();

                    string query = @"UPDATE Chambres 
                             SET NomChambre = @NomChambre, 
                                 Description = @Description, 
                                 Capacité = @Capacité , 
                                 TypeId = @TypeId, 
                                 Statut = @Statut, 
                                 imageChambre1 = @ImageChambre1, 
                                 imageChambre2 = @ImageChambre2, 
                                 imageChambre3 = @ImageChambre3 
                             WHERE NumChambre = @NumChambre";

                    SqlCommand cmd = new SqlCommand(query, cn);

                    cmd.Parameters.AddWithValue("@NomChambre", newRoomName);
                    cmd.Parameters.AddWithValue("@Description", newDescription);
                    cmd.Parameters.AddWithValue("@Capacité ", newCapacity);
                    cmd.Parameters.AddWithValue("@TypeId", newTypeId);
                    cmd.Parameters.AddWithValue("@Statut", newStatus);
                    cmd.Parameters.AddWithValue("@ImageChambre1", newImage1);
                    cmd.Parameters.AddWithValue("@ImageChambre2", newImage2);
                    cmd.Parameters.AddWithValue("@ImageChambre3", newImage3);
                    cmd.Parameters.AddWithValue("@NumChambre", selectedRoom.numChambre);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        PopupForm.IsOpen = false;
                        MessageBox.Show("Room details updated successfully!");
                        
                        afficher(); // Refresh the room list
                    }
                    else
                    {
                        PopupForm.IsOpen = false;
                        MessageBox.Show("No rows were updated. Please try again.");
                    }
                }
            }
            catch (Exception ex)
            {
                PopupForm.IsOpen = false;
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void loadComboboxpopUpForm1()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the connection
                    cn.Open();

                    // Define the query
                    string query = "SELECT id, nomType FROM TypeChambres";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // Create a list to hold items
                            List<KeyValuePair<int, string>> items = new List<KeyValuePair<int, string>>();

                            while (reader.Read())
                            {
                                // Add each record to the list
                                items.Add(new KeyValuePair<int, string>(
                                    Convert.ToInt32(reader["id"]),
                                    reader["nomType"].ToString()
                                ));
                            }

                            // Bind the ComboBox
                            TypeComboBox1.ItemsSource = items;
                            TypeComboBox1.DisplayMemberPath = "Value"; // Display TypeName
                            TypeComboBox1.SelectedValuePath = "Key";   // Store TypeId as the value
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }


        }
        private void loadComboboxpopUpForm()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the connection
                    cn.Open();

                    // Define the query
                    string query = "SELECT id, nomType FROM TypeChambres";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // Create a list to hold items
                            List<KeyValuePair<int, string>> items = new List<KeyValuePair<int, string>>();

                            while (reader.Read())
                            {
                                // Add each record to the list
                                items.Add(new KeyValuePair<int, string>(
                                    Convert.ToInt32(reader["id"]),
                                    reader["nomType"].ToString()
                                ));
                            }

                            // Bind the ComboBox
                            TypeComboBox.ItemsSource = items;
                            TypeComboBox.DisplayMemberPath = "Value"; // Display TypeName
                            TypeComboBox.SelectedValuePath = "Key";   // Store TypeId as the value
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }


        }
        private void ajouterButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Récupérer les valeurs des champs dans le popup
                int newNumber = Convert.ToInt32(RoomnumberTextBox1.Text);
                string newRoomName = RoomNameTextBox1.Text;
                string newDescription = DescriptionTextBox1.Text;
                int newCapacity = Convert.ToInt32(CapacityTextBox1.Text);

                // Récupérer la valeur sélectionnée du ComboBox
                if (TypeComboBox1.SelectedValue == null)
                {
                    PopupForm1.IsOpen = false;
                    MessageBox.Show("Veuillez sélectionner un type.");
                    return;
                }
                int newTypeId = (int)TypeComboBox1.SelectedValue;

                // Récupérer les chemins d'image en vérifiant les valeurs nulles
                string newImage1 = ImagePreview11.Source != null ? ImagePreview11.Source.ToString().Remove(0, 8) : null;
                string newImage2 = ImagePreview21.Source != null ? ImagePreview21.Source.ToString().Remove(0, 8) : null;
                string newImage3 = ImagePreview31.Source != null ? ImagePreview31.Source.ToString().Remove(0, 8) : null;

                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the database connection
                    cn.Open();

                    // Create the SQL query
                    string query = @"
                INSERT INTO Chambres (NumChambre, NomChambre, Description, imageChambre1, imageChambre2, imageChambre3, capacité, TypeId, statut) 
                VALUES (@NumChambre, @NomChambre, @Description, @Image1, @Image2, @Image3, @Capacité , @TypeId,@Statut )";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        // Add parameters
                        cmd.Parameters.AddWithValue("@NumChambre", newNumber);
                        cmd.Parameters.AddWithValue("@NomChambre", newRoomName);
                        cmd.Parameters.AddWithValue("@Description", newDescription);
                        cmd.Parameters.AddWithValue("@Image1", (object)newImage1 ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Image2", (object)newImage2 ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Image3", (object)newImage3 ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Capacité ", newCapacity);
                        cmd.Parameters.AddWithValue("@TypeId", newTypeId);
                        cmd.Parameters.AddWithValue("@Statut", 0);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            PopupForm1.IsOpen = false;
                            MessageBox.Show("Chambre ajoutée avec succès !");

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


        private void CancelPopup_Click(object sender, RoutedEventArgs e)
        {
            // Close the popup without making changes
            PopupForm.IsOpen = false;
            PopupForm1.IsOpen = false;



         
        }

      

       /* private void gridList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Your custom logic for when the selection changes in the DataGrid.
            var selectedRoom = gridList.SelectedItem as Chambre;
            if (selectedRoom != null)
            {
                // Optionally, you can pre-fill fields or handle the selected room.
                RoomNameTextBox.Text = selectedRoom.nomChambre;
                DescriptionTextBox.Text = selectedRoom.description;
                CapacityTextBox.Text = selectedRoom.Capacité .ToString();
                TypeIdTextBox.Text = selectedRoom.typeId.ToString();
                StatusTextBox.Text = selectedRoom.statut.ToString();

                // Open the popup for room details
                PopupForm.IsOpen = true;
            }
        }*/
        // Populate the ComboBox with sorting and filtering options
        private void loadcomboboxFiltre()
        {
            try
            {
                // Define a list of filters
                List<string> filters = new List<string> { "Choisir", "Numéro croissant", "Numéro décroissant", "capacité croissant","capacité decroissant", "les chambre vide", "les chambre non Desponible" };

                // Bind the filters to the ComboBox
                comboBoxSortAndFilter.ItemsSource = filters;

                // Set the default selected item to "Choisir"
                comboBoxSortAndFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des filtres : " + ex.Message);
            }
        }

        private void SelectImage1_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };

            if (dialog.ShowDialog() == true)
            {
                string filePath = dialog.FileName;

                // Mettre à jour le chemin de l'image dans votre objet chambre (si nécessaire)
                // Par exemple, vous pouvez mettre à jour une propriété spécifique de la chambre sélectionnée.
                var selectedRoom = gridList.SelectedItem as Chambre;
                if (selectedRoom != null)
                {
                    selectedRoom.imageChambre1 = filePath;
                }

                // Afficher l'image choisie
                ImagePreview1.Source = new BitmapImage(new Uri(filePath));
                PopupForm.IsOpen = true;
            }
        }



        private void SelectImage2_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };

            if (dialog.ShowDialog() == true)
            {
                string filePath = dialog.FileName;

                // Mettre à jour le chemin de l'image dans votre objet chambre (si nécessaire)
                // Par exemple, vous pouvez mettre à jour une propriété spécifique de la chambre sélectionnée.
                var selectedRoom = gridList.SelectedItem as Chambre;
                if (selectedRoom != null)
                {
                    
                    selectedRoom.imageChambre2 = filePath;
                }

                // Afficher l'image choisie
                ImagePreview2.Source = new BitmapImage(new Uri(filePath));
                PopupForm.IsOpen = true;


            }
        }

        private void SelectImage3_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };
            if (dialog.ShowDialog() == true)
            {
                string filePath = dialog.FileName;

                // Mettre à jour le chemin de l'image dans votre objet chambre (si nécessaire)
                // Par exemple, vous pouvez mettre à jour une propriété spécifique de la chambre sélectionnée.
                var selectedRoom = gridList.SelectedItem as Chambre;
                if (selectedRoom != null)
                {
                    selectedRoom.imageChambre3 = filePath;
                }

                // Afficher l'image choisie
                ImagePreview3.Source = new BitmapImage(new Uri(filePath));
                PopupForm.IsOpen = true;

            }
        }

        private void SelectImage11_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };

            if (dialog.ShowDialog() == true)
            {
                string filePath = dialog.FileName;

                // Mettre à jour le chemin de l'image dans votre objet chambre (si nécessaire)
                // Par exemple, vous pouvez mettre à jour une propriété spécifique de la chambre sélectionnée.
                var selectedRoom = gridList.SelectedItem as Chambre;
                if (selectedRoom != null)
                {
                    selectedRoom.imageChambre1 = filePath;
                }

                // Afficher l'image choisie
                ImagePreview11.Source = new BitmapImage(new Uri(filePath));
                PopupForm1.IsOpen = true;

            }
        }



        private void SelectImage21_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };

            if (dialog.ShowDialog() == true)
            {
                string filePath = dialog.FileName;

                // Mettre à jour le chemin de l'image dans votre objet chambre (si nécessaire)
                // Par exemple, vous pouvez mettre à jour une propriété spécifique de la chambre sélectionnée.
                var selectedRoom = gridList.SelectedItem as Chambre;
                if (selectedRoom != null)
                {

                    selectedRoom.imageChambre2 = filePath;
                }

                // Afficher l'image choisie
                ImagePreview21.Source = new BitmapImage(new Uri(filePath));
                PopupForm1.IsOpen = true;


            }
        }

        private void SelectImage31_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };
            if (dialog.ShowDialog() == true)
            {
                string filePath = dialog.FileName;

                // Mettre à jour le chemin de l'image dans votre objet chambre (si nécessaire)
                // Par exemple, vous pouvez mettre à jour une propriété spécifique de la chambre sélectionnée.
                var selectedRoom = gridList.SelectedItem as Chambre;
                if (selectedRoom != null)
                {
                    selectedRoom.imageChambre3 = filePath;
                }

                // Afficher l'image choisie
                ImagePreview31.Source = new BitmapImage(new Uri(filePath));
                PopupForm1.IsOpen = true;

            }
        }

        private void AjouterChambre_Click(object sender, RoutedEventArgs e)
        {
            loadComboboxpopUpForm1();
            PopupForm1.IsOpen = true;


        }




        private void comboBoxFiltre_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboBoxSortAndFilter.SelectedItem != null)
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
                        afficherParCapacité ("asc");
                        break;
                    case "capacité decroissant":
                        afficherParCapacité ("desc");
                        break;
                    case "les chambre vide":
                        afficherParStatut(0);
                        break;
                    case "les chambre non Desponible":
                        afficherParStatut(1);
                        break;
                    default:
                        // Clear the grid if the filter is not recognized
                        gridList.ItemsSource = null;
                        MessageBox.Show("Veuillez choisir un filtre valide.");
                        break;
                }
            }
        }
    }
}
