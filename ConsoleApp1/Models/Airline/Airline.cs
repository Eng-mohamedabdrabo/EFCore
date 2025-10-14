using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models.Airline
{
    public class Airline
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public string Address { get; set; }
        public List<Phone> Phones { get; set; }
        public List<Employee> Employees { get; set; }
        public List<Transaction> Transactions { get; set; }
        public List<Aircraft> Aircrafts { get; set; }
    }
}
