using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp3.Models.enums;


namespace HotelApi.Models
{
   public class Chambre
    {

        public int Id { get; set; } // Clé primaire
        public int numChambre { get; set; }
        public String ? nomChambre { get; set; }
        public String? description { get; set; }
    
        public String? imageChambre1 { get; set; }
        public String? imageChambre2 { get; set; }
        public String? imageChambre3 { get; set; }
        public int Capacité { get; set; }
        public TypeChambre type { get; set; }
        public List<Reservation> Reservations { get; set; }

        public StatutChambre statut { get; set; } = StatutChambre.Vide;
        public BitmapImage? ImageSource1
        {
            get
            {
                if (!string.IsNullOrEmpty(imageChambre1) && File.Exists(imageChambre1))
                {
                    return new BitmapImage(new Uri(imageChambre1, UriKind.Absolute));
                }
                return null;
            }
        }
        public BitmapImage? ImageSource2
        {
            get
            {
                if (!string.IsNullOrEmpty(imageChambre2) && File.Exists(imageChambre2))
                {
                    return new BitmapImage(new Uri(imageChambre2, UriKind.Absolute));
                }
                return null;
            }
        }
        public BitmapImage? ImageSource3
        {
            get
            {
                if (!string.IsNullOrEmpty(imageChambre3) && File.Exists(imageChambre3))
                {
                    return new BitmapImage(new Uri(imageChambre3, UriKind.Absolute));
                }
                return null;
            }
        }
        public override string ToString()
        {
            return numChambre.ToString();
        }


    }
}
