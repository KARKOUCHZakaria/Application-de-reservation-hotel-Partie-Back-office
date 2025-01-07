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
using System.Data.SqlClient;
using WpfApp3.Models;

using static HotelApi.Models.Chambre;
using static WpfApp3.Models.Payment;
using static HotelApi.Models.Reservation;
using WpfApp3.Models.enums;


namespace HotelApi.pages
{
    /// <summary>
    /// Interaction logic for reservationPage.xaml
    /// </summary>
    public partial class reservationPage : Page
    {
        public reservationPage()
        {
            InitializeComponent();
            afficher();
            loadComobobox();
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
        private Client getClientById(int id)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the database connection
                    cn.Open();

                    // Correct SQL query with necessary fields
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Clients WHERE id = @id", cn);
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Client
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Nom = reader["Nom"]?.ToString(),
                                Prenom = reader["Prenom"]?.ToString(),
                                Tel = reader["Tel"].ToString(),
                                Mail = reader["Mail"]?.ToString(),
                                Mdps = reader["Mdps"]?.ToString(),
                                VerifiedEmail = Convert.ToBoolean(reader["VerifiedEmail"]),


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
        private Chambre getChambreById(int id) {

            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the database connection
                    cn.Open();

                    // Correct SQL query with necessary fields
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Chambres WHERE id = @id", cn);
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Chambre
                            {

                                numChambre = Convert.ToInt32(reader["NumChambre"]),
                                nomChambre = reader["NomChambre"]?.ToString(),
                                description = reader["Description"]?.ToString(),
                                imageChambre1 = reader["imageChambre1"]?.ToString(),
                                imageChambre2 = reader["imageChambre2"]?.ToString(),
                                imageChambre3 = reader["imageChambre3"]?.ToString(),
                                Capacité = Convert.ToInt32(reader["capacité"]),
                                type = typeById(Convert.ToInt32(reader["TypeId"])), // Adjust if this should be a string
                                statut = (StatutChambre)Enum.Parse(typeof(StatutChambre), reader["statut"].ToString())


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
        private Payment getPayementById(int id)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the database connection
                    cn.Open();

                    // Correct SQL query with necessary fields
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Payments WHERE id = @id", cn);
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Payment
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                mode = (ModePayment)Enum.Parse(typeof(ModePayment), reader["ModePayment"].ToString())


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
        private void afficher()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    cn.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT * from Reservations", cn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<Reservation> rs = new List<Reservation>();

                        while (reader.Read())
                        {
                           rs.Add(new Reservation
                            {


                               Id = Convert.ToInt32(reader["Id"]),
                               DateArrive = Convert.ToDateTime( reader["DateArrive"]),
                               DateDepart = Convert.ToDateTime(reader["DateDepart"]),

                               CoutTotal = (float)Convert.ToDouble(reader["CoutTotal"]),
                               Statut = (StatuReservation)Enum.Parse(typeof(StatuReservation), reader["statut"].ToString()),
                               payment = getPayementById(Convert.ToInt32(reader["paymentId"])),
                               client =getClientById(Convert.ToInt32(reader["clientId"])),
                               chambre =getChambreById(Convert.ToInt32(reader["chambreId"]))

                           });
                        }

                        // Bind the list to the grid
                        reservationgridList.ItemsSource = rs;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        public List<Client> ClientByname(string name)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    cn.Open();
                    List<Client> c = new List<Client>();

                    string query = "SELECT * FROM Clients WHERE Nom LIKE @name OR Prenom LIKE @name";
                    SqlCommand cmd = new SqlCommand(query, cn);
                    cmd.Parameters.AddWithValue("@name", "%" + name + "%");

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            c.Add(new Client
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Nom = reader["Nom"]?.ToString(),
                                Prenom = reader["Prenom"]?.ToString(),
                                Tel = reader["Tel"].ToString(),
                                Mail = reader["Mail"]?.ToString(),
                                Mdps = reader["Mdps"]?.ToString(),
                                VerifiedEmail = Convert.ToBoolean(reader["VerifiedEmail"]),
                            });
                        }
                    }

                    return c;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
                return new List<Client>(); // Retourne une liste vide en cas d'erreur
            }
        }


        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            uncheckButton();
            try
            {
                string searchTerm = searchetxt.Text.Trim();
                List<Client> clients = ClientByname(searchTerm);

                if (clients.Count == 0)
                {
                    reservationgridList.ItemsSource = null; // Efface la liste si aucun résultat
                    return;
                }

                List<Reservation> rs = new List<Reservation>();

                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    cn.Open();

                    string query = "SELECT * FROM Reservations WHERE clientId = @id";
                    foreach (Client t in clients)
                    {
                        SqlCommand cmd = new SqlCommand(query, cn);
                        cmd.Parameters.AddWithValue("@id", t.Id);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                rs.Add(new Reservation
                                {


                                    Id = Convert.ToInt32(reader["Id"]),
                                    DateArrive = Convert.ToDateTime(reader["DateArrive"]),
                                    DateDepart = Convert.ToDateTime(reader["DateDepart"]),

                                    CoutTotal = (float)Convert.ToDouble(reader["CoutTotal"]),
                                    Statut = (StatuReservation)Enum.Parse(typeof(StatuReservation), reader["statut"].ToString()),
                                    payment = getPayementById(Convert.ToInt32(reader["paymentId"])),
                                    client = getClientById(Convert.ToInt32(reader["clientId"])),
                                    chambre = getChambreById(Convert.ToInt32(reader["chambreId"]))

                                });
                            }
                        }
                    }

                    reservationgridList.ItemsSource = rs; // Mise à jour de la source de données
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }


    
    private void confirmation_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Check if a room is selected in the list
                var selectedrs = reservationgridList.SelectedItem as Reservation;



                // Connect to the database and manage resources
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    cn.Open();

                    if (selectedrs.Statut == StatuReservation.Payé)
                    {
                        MessageBox.Show("Reservation est Déjà confirmé");
                        return;


                    }
                    // SQL command to delete the room from the database
                    string query = @"Update Reservations SET Statut = 1 WHERE id = @id";

                    SqlCommand cmd = new SqlCommand(query, cn);

                    // Add the parameter to the SQL command
                    cmd.Parameters.AddWithValue("@id", selectedrs.Id);

                    // Execute the delete command
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("La réservation a été confirmée avec succès !");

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
        private void afficherParDateArrive(string descasc)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the database connection
                    cn.Open();

                    // Vérifiez que la valeur de descAsc est sécurisée
                    string orderClause = (descasc.ToUpper() == "ASC") ? "ASC" : "DESC";
                    string query = $"SELECT * FROM Reservations ORDER BY DateArrive {orderClause}";

                    SqlCommand cmd = new SqlCommand(query, cn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<Reservation> rs = new List<Reservation>();

                        while (reader.Read())
                        {
                            rs.Add(new Reservation
                            {


                                Id = Convert.ToInt32(reader["Id"]),
                                DateArrive = Convert.ToDateTime(reader["DateArrive"]),
                                DateDepart = Convert.ToDateTime(reader["DateDepart"]),

                                CoutTotal = (float)Convert.ToDouble(reader["CoutTotal"]),
                                Statut = (StatuReservation)Enum.Parse(typeof(StatuReservation), reader["statut"].ToString()),
                                payment = getPayementById(Convert.ToInt32(reader["paymentId"])),
                                client = getClientById(Convert.ToInt32(reader["clientId"])),
                                chambre = getChambreById(Convert.ToInt32(reader["chambreId"]))

                            });
                        }

                        reservationgridList.ItemsSource = rs;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        private void afficherParDateDepart(string descasc)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the database connection
                    cn.Open();

                    // Vérifiez que la valeur de descAsc est sécurisée
                    string orderClause = (descasc.ToUpper() == "ASC") ? "ASC" : "DESC";
                    string query = $"SELECT * FROM Reservations ORDER BY DateDepart {orderClause}";

                    SqlCommand cmd = new SqlCommand(query, cn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<Reservation> rs = new List<Reservation>();

                        while (reader.Read())
                        {
                            rs.Add(new Reservation
                            {


                                Id = Convert.ToInt32(reader["Id"]),
                                DateArrive = Convert.ToDateTime(reader["DateArrive"]),
                                DateDepart = Convert.ToDateTime(reader["DateDepart"]),

                                CoutTotal = (float)Convert.ToDouble(reader["CoutTotal"]),
                                Statut = (StatuReservation)Enum.Parse(typeof(StatuReservation), reader["statut"].ToString()),
                                payment = getPayementById(Convert.ToInt32(reader["paymentId"])),
                                client = getClientById(Convert.ToInt32(reader["clientId"])),
                                chambre = getChambreById(Convert.ToInt32(reader["chambreId"]))

                            });
                        }

                        reservationgridList.ItemsSource = rs;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        private void afficherParCout(string descasc)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the database connection
                    cn.Open();

                    // Vérifiez que la valeur de descAsc est sécurisée
                    string orderClause = (descasc.ToUpper() == "ASC") ? "ASC" : "DESC";
                    string query = $"SELECT * FROM Reservations ORDER BY CoutTotal {orderClause}";

                    SqlCommand cmd = new SqlCommand(query, cn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<Reservation> rs = new List<Reservation>();

                        while (reader.Read())
                        {
                            rs.Add(new Reservation
                            {


                                Id = Convert.ToInt32(reader["Id"]),
                                DateArrive = Convert.ToDateTime(reader["DateArrive"]),
                                DateDepart = Convert.ToDateTime(reader["DateDepart"]),

                                CoutTotal = (float)Convert.ToDouble(reader["CoutTotal"]),
                                Statut = (StatuReservation)Enum.Parse(typeof(StatuReservation), reader["statut"].ToString()),
                                payment = getPayementById(Convert.ToInt32(reader["paymentId"])),
                                client = getClientById(Convert.ToInt32(reader["clientId"])),
                                chambre = getChambreById(Convert.ToInt32(reader["chambreId"]))

                            });
                        }

                        reservationgridList.ItemsSource = rs;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        private void afficherParStatut(int i)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    // Open the database connection
                    cn.Open();

                    // Vérifiez que la valeur de descAsc est sécurisée
                    

                    SqlCommand cmd = new SqlCommand("SELECT * FROM Reservations WHERE Statut = @i", cn);
                    cmd.Parameters.AddWithValue("@i", i);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<Reservation> rs = new List<Reservation>();

                        while (reader.Read())
                        {
                            rs.Add(new Reservation
                            {


                                Id = Convert.ToInt32(reader["Id"]),
                                DateArrive = Convert.ToDateTime(reader["DateArrive"]),
                                DateDepart = Convert.ToDateTime(reader["DateDepart"]),

                                CoutTotal = (float)Convert.ToDouble(reader["CoutTotal"]),
                                Statut = (StatuReservation)Enum.Parse(typeof(StatuReservation), reader["statut"].ToString()),
                                payment = getPayementById(Convert.ToInt32(reader["paymentId"])),
                                client = getClientById(Convert.ToInt32(reader["clientId"])),
                                chambre = getChambreById(Convert.ToInt32(reader["chambreId"]))

                            });
                        }

                        reservationgridList.ItemsSource = rs;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        private void DeletePopup_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                // Check if a room is selected in the list
                var selectedReservation = reservationgridList.SelectedItem as Reservation;
             

                // Ask for confirmation before deleting
                var result = MessageBox.Show(
                    "Are you sure you want to delete this reservation?",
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
                    string query = @"DELETE FROM Reservations WHERE Id = @id";

                    SqlCommand cmd = new SqlCommand(query, cn);

                    // Add the parameter to the SQL command
                    cmd.Parameters.AddWithValue("@id", selectedReservation.Id);

                    // Execute the delete command
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("reservation deleted successfully!");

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

        private void DateArriveCroissantbtn_Checked(object sender, RoutedEventArgs e)
        {
            afficherParDateArrive("asc");

        }

        private void DateArriveDecroissantbtn_Checked(object sender, RoutedEventArgs e)
        {
            afficherParDateArrive("desc");

        }

        private void DateDepartCroissantbtn_Checked(object sender, RoutedEventArgs e)
        {
            afficherParDateDepart("asc");
        }

        private void DateDepartDecroissantbtn_Checked(object sender, RoutedEventArgs e)
        {
            afficherParDateDepart("desc");


        }

        private void CoutTotalCroissantbtn_Checked(object sender, RoutedEventArgs e)
        {
            afficherParCout("asc");
        }

        private void CoutTotalDecroissantbtn_Checked(object sender, RoutedEventArgs e)
        {
            afficherParCout("desc");

        }

        private void StatutPayebtn_Checked(object sender, RoutedEventArgs e)
        {
            afficherParStatut(1);

        }

        private void satutEnAttentebtn_Checked(object sender, RoutedEventArgs e)
        {
            afficherParStatut(0);

        }
        private void loadComobobox()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    cn.Open();
                    string query = "SELECT * FROM Payments";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            List<KeyValuePair<int, string>> items = new List<KeyValuePair<int, string>>();

                            // Add the default option
                            items.Add(new KeyValuePair<int, string>(-1, "Choisir"));

                            while (reader.Read())
                            {
                                items.Add(new KeyValuePair<int, string>(
                                    Convert.ToInt32(reader["id"]),
                                    ((ModePayment)Enum.Parse(typeof(ModePayment), reader["ModePayment"].ToString())).ToString()
                                ));
                            }

                            // Bind the ComboBox
                            modePayementCombobox.ItemsSource = items;
                            modePayementCombobox.DisplayMemberPath = "Value"; // Display payment name
                            modePayementCombobox.SelectedValuePath = "Key";   // Use ID as the value
                            modePayementCombobox.SelectedIndex = 0;          // Set default selection to "Choisir"
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        private void uncheckButton()
        {
            DateArriveCroissantbtn.IsChecked = false;
            DateArriveDecroissantbtn.IsChecked = false;
            DateDepartCroissantbtn.IsChecked = false;
            DateDepartDecroissantbtn.IsChecked = false;
            StatutPayebtn.IsChecked = false;
            satutEnAttentebtn.IsChecked = false;
            CoutTotalCroissantbtn.IsChecked = false;
            CoutTotalDecroissantbtn.IsChecked = false;

        }

        private void modePayementCombobox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            uncheckButton();
            if (modePayementCombobox.SelectedValue == null || (int)modePayementCombobox.SelectedValue == -1)
            {
                afficher();
                return;
            }

            int payId = (int)modePayementCombobox.SelectedValue;

            try
            {
                using (SqlConnection cn = new SqlConnection("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;"))
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Reservations WHERE PaymentId = @i", cn);
                    cmd.Parameters.AddWithValue("@i", payId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        List<Reservation> rs = new List<Reservation>();

                        while (reader.Read())
                        {
                            rs.Add(new Reservation
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                DateArrive = Convert.ToDateTime(reader["DateArrive"]),
                                DateDepart = Convert.ToDateTime(reader["DateDepart"]),
                                CoutTotal = (float)Convert.ToDouble(reader["CoutTotal"]),
                                Statut = (StatuReservation)Enum.Parse(typeof(StatuReservation), reader["statut"].ToString()),
                                payment = getPayementById(Convert.ToInt32(reader["paymentId"])),
                                client = getClientById(Convert.ToInt32(reader["clientId"])),
                                chambre = getChambreById(Convert.ToInt32(reader["chambreId"]))
                            });
                        }

                        reservationgridList.ItemsSource = rs;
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
