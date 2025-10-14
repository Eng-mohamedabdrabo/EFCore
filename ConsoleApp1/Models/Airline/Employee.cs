using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models.Airline
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string Qualifications { get; set; }
        public int AirlineId { get; set; }
        public Airline Airline { get; set; }
    }

}
