using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp3.Models
{
    public class ClientMap : ClassMap<Client>
    {
        public ClientMap()
        {
            Map(m => m.Nom).Name("Nom");
            Map(m => m.Prenom).Name("Prenom");
            Map(m => m.Tel).Name("Tel");
            Map(m => m.Mail).Name("Mail");
            Map(m => m.Mdps).Name("Mdps");
            Map(m => m.VerifiedEmail).Name("VerifiedEmail");

            // Ignorer explicitement l'ID pour éviter des conflits
            Map(m => m.Id).Ignore();
        }
    }
}