using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp3.Models.enums;


namespace WpfApp3.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public ModePayment mode { get; set; }
        public override string ToString()
        {
            return mode.ToString(); 

        }
    }
   
}
