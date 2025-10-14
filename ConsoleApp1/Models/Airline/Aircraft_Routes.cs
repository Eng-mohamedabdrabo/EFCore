using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models.Airline
{
    public class AircraftRoute
    {
        public int Id { get; set; }
        public int AircraftId { get; set; }
        public Aircraft Aircraft { get; set; }
        public int RouteId { get; set; }
        public Route Route { get; set; }
        public TimeSpan Duration { get; set; }
        public decimal Price { get; set; }
    }
}
