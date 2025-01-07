using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace WpfApp3.Models
{
    public class Client
    {
       


        // Propriétés publiques
        public int Id { get; set; }
        public string Nom { get; set; }=string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Tel { get; set; } = string.Empty;
        public string Mail { get; set; }= string.Empty;
        public string Mdps { get; set; } = string.Empty;
        public bool VerifiedEmail { get; set; }

        public override string ToString()
        {
            return Nom +" "+ Prenom ;
        }

    }

}


