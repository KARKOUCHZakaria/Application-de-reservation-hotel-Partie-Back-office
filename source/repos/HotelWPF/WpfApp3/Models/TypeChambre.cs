using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelApi.Models
{
   public class TypeChambre
    {
        public int id { get; set; }
        public string? nomType { get; set; }
        public string? description { get; set; }
        public double tarif { get; set; }
        public List<Chambre> Chambres { get; set; }



        public override String ToString()
        {
            return nomType;
        }
    }
}
