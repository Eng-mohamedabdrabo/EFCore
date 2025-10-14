using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models.Airline
{
    public class Phone
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public int AirlineId { get; set; }
        public Airline Airline { get; set; }
    }
}
