using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp3.Models;
using WpfApp3.Models.enums;


namespace HotelApi.Models
{
    public class Reservation
    {
       

        public int Id { get; set; }
        public DateTime? DateArrive { get; set; }
        public DateTime? DateDepart { get; set; }
        public double CoutTotal { get; set; }
        public StatuReservation Statut { get; set; }=StatuReservation.EnAttente;
        public Payment payment { get; set; }
        public Client client { get; set; }
        public Chambre chambre { get; set; }

    }

}
