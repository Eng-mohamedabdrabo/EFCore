using ConsoleApp1.data;
using ConsoleApp1.Models.Airline;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new AirlineDbContext())
            {
                #region Insert EgyptAir Airline
                var egyptAir = new Airline
                {
                    Name = "EgyptAir",
                    ContactPerson = "Ahmed Ali",
                    Address = "Cairo",
                    Phones = new List<Phone>
        {
            new Phone { Number = "0123456789" },
            new Phone { Number = "0113654789" }
        }
                };
                context.Airlines.Add(egyptAir);
                context.SaveChanges();
                #endregion

                #region Add Aircraft Model01
                var aircraft = new Aircraft
                {
                    Model = "Model01",
                    Capacity = 180,
                    AirlineId = egyptAir.Id
                };
                context.Aircrafts.Add(aircraft);
                context.SaveChanges();
                #endregion

                #region Record Transaction for EgyptAir
                var transaction = new Transaction
                {
                    Description = "Tickets",
                    Amount = 50000,
                    Date = DateTime.Now,
                    AirlineId = egyptAir.Id
                };
                context.Transactions.Add(transaction);
                context.SaveChanges();
                #endregion

                #region Select Employees of EgyptAir
                var egyptAirEmployees = context.Employees
                    .Where(e => e.Airline.Name == "EgyptAir")
                    .ToList();
                #endregion

                #region Show EgyptAir Transactions
                var egyptAirTransactions = context.Transactions
                    .Where(t => t.Airline.Name == "EgyptAir")
                    .Select(t => new { t.Id, t.Description, t.Amount })
                    .ToList();
                #endregion

                #region Count Employees per Airline
                var employeeCounts = context.Employees
                    .GroupBy(e => e.Airline.Name)
                    .Select(g => new { Airline = g.Key, Count = g.Count() })
                    .ToList();
                #endregion

                #region Update Aircraft Capacity
                var model01 = context.Aircrafts.FirstOrDefault(a => a.Model == "Model01");
                if (model01 != null)
                {
                    model01.Capacity = 200;
                    context.SaveChanges();
                }
                #endregion

                #region Delete Transactions Older Than 2020
                var oldTransactions = context.Transactions
                    .Where(t => t.Date.Year < 2020)
                    .ToList();
                context.Transactions.RemoveRange(oldTransactions);
                context.SaveChanges();
                #endregion

                #region Insert Route Cairo to Dubai
                var route = new Route
                {
                    Origin = "Cairo",
                    Destination = "Dubai",
                    Classification = "International",
                    Distance = 2400
                };
                context.Routes.Add(route);
                context.SaveChanges();
                #endregion

                #region Assign Aircraft to Route
                var aircraftRoute = new AircraftRoute
                {
                    AircraftId = model01.Id,
                    RouteId = route.Id,
                    Duration = TimeSpan.FromHours(4),
                    Price = 3000
                };
                context.AircraftRoutes.Add(aircraftRoute);
                context.SaveChanges();
                #endregion
            }

        }
    }
}
