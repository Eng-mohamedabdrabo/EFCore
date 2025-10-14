namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new AirlineDbContext())
            {
                #region 1. Load "EgyptAir" With all its aircrafts and their routes
                var egyptAir = context.Airlines
                    .Include(a => a.Aircrafts)
                        .ThenInclude(ac => ac.AircraftRoutes)
                            .ThenInclude(ar => ar.Route)
                    .FirstOrDefault(a => a.Name == "EgyptAir");
                #endregion

                #region 2. Retrieve all airlines with their employees and employee qualifications
                var airlinesWithEmployees = context.Airlines
                    .Include(a => a.Employees)
                    .ToList(); // Assuming qualifications are stored as string in Employee. If separate entity, use ThenInclude.
                #endregion

                #region 3. Load all airlines with transactions where Amount > 10000
                var airlinesWithFilteredTransactions = context.Airlines
                    .Include(a => a.Transactions.Where(t => t.Amount > 10000))
                    .ToList();
                #endregion

                #region 4. Select all routes with aircraft models assigned
                var routesWithAircraftModels = context.Routes
                    .Include(r => r.AircraftRoutes)
                        .ThenInclude(ar => ar.Aircraft)
                    .Select(r => new
                    {
                        r.Origin,
                        r.Destination,
                        AircraftModels = r.AircraftRoutes.Select(ar => ar.Aircraft.Model).ToList()
                    })
                    .ToList();
                #endregion

                #region 5. Retrieve all aircrafts with their airline and airline’s phones
                var aircraftsWithAirlineAndPhones = context.Aircrafts
                    .Include(ac => ac.Airline)
                        .ThenInclude(al => al.Phones)
                    .ToList();
                #endregion

                using (var context = new AirlineDbContext())
                {
                    #region 1. List all employees with their airline name
                    var employeesWithAirline = context.Employees
                        .Select(e => new
                        {
                            e.Name,
                            AirlineName = e.Airline.Name
                        })
                        .ToList();
                    #endregion

                    #region 2. Show all routes with aircraft model and airline name
                    var routesWithAircraftAndAirline = context.AircraftRoutes
                        .Select(ar => new
                        {
                            RouteOrigin = ar.Route.Origin,
                            RouteDestination = ar.Route.Destination,
                            AircraftModel = ar.Aircraft.Model,
                            AirlineName = ar.Aircraft.Airline.Name
                        })
                        .ToList();
                    #endregion

                    #region 3. For each airline, list its aircraft models
                    var airlineAircraftModels = context.Airlines
                        .Select(a => new
                        {
                            AirlineName = a.Name,
                            Models = a.Aircrafts.Select(ac => ac.Model).ToList()
                        })
                        .ToList();
                    #endregion

                    #region 4. Show transactions > 20000 with airline name
                    var transactionsWithAirline = context.Transactions
                        .Where(t => t.Amount > 20000)
                        .Select(t => new
                        {
                            t.Id,
                            t.Amount,
                            t.Description,
                            AirlineName = t.Airline.Name
                        })
                        .ToList();
                    #endregion
                }

            }

        }
    }
}
