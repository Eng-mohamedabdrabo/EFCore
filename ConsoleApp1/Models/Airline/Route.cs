using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models.Airline
{
    public class Route
    {
        public int Id { get; set; }
        public string Classification { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public int Distance { get; set; }
        public List<AircraftRoute> AircraftRoutes { get; set; }
    }

}
