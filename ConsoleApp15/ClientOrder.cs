namespace ConsoleApp15
{
    class Client
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    class Order
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime Date { get; set; }
        public double Amount { get; set; }
    }

    static public class ClientOrder
    {
        public static void Realization()
        {
            var clients = new List<Client>
            {
                new Client { Id = 1, Name = "Ivan" },
                new Client { Id = 2, Name = "Oleg" },
                new Client { Id = 3, Name = "Artur" }
            };

            var orders = new List<Order>
            {
                new Order { Id = 1, ClientId = 1, Date = new DateTime(2024, 1, 10), Amount = 500 },
                new Order { Id = 2, ClientId = 1, Date = new DateTime(2024, 2, 5), Amount = 800 },
                new Order { Id = 3, ClientId = 2, Date = new DateTime(2024, 1, 20), Amount = 300 },
                new Order { Id = 4, ClientId = 2, Date = new DateTime(2024, 2, 15), Amount = 900 },
                new Order { Id = 5, ClientId = 3, Date = new DateTime(2024, 2, 25), Amount = 1500 }
            };

            var totalPerClient = orders.GroupBy(o => o.ClientId).Select(g => new { ClientId = g.Key, Total = g.Sum(o => o.Amount) });
            Console.WriteLine("Total purchases for each client:");
            foreach (var t in totalPerClient)
            {
                var clientName = clients.First(c => c.Id == t.ClientId).Name;
                Console.WriteLine($"{clientName}: {t.Total}");
            }
            Console.WriteLine();

            var topClient = totalPerClient.OrderByDescending(x => x.Total).First();
            Console.WriteLine("Client who spent the most money:");
            Console.WriteLine($"{clients.First(c => c.Id == topClient.ClientId).Name}: {topClient.Total}");
            Console.WriteLine();

            var clientStats = clients.Select(c =>
            {
                var co = orders.Where(o => o.ClientId == c.Id);
                return new
                {
                    c.Name,
                    Count = co.Count(),
                    Avg = co.Any() ? co.Average(o => o.Amount) : 0
                };
            });
            Console.WriteLine("Client statistics:");
            foreach (var cs in clientStats)
            {
                Console.WriteLine($"{cs.Name}: Number of orders = {cs.Count}, Average order = {cs.Avg}");
            }
            Console.WriteLine();

            var maxOrderPerClient = orders.GroupBy(o => o.ClientId).Select(g => new { ClientId = g.Key, Max = g.Max(o => o.Amount) });
            Console.WriteLine("Most expensive order of each client:");
            foreach (var mo in maxOrderPerClient)
            {
                var clientName = clients.First(c => c.Id == mo.ClientId).Name;
                Console.WriteLine($"{clientName}: {mo.Max}");
            }
            Console.WriteLine();

            var richClients = orders.GroupBy(o => o.ClientId).Where(g => g.Sum(o => o.Amount) > 1000 && g.Count() >= 2).Select(g => g.Key);
            Console.WriteLine("Clients with total orders > 1000 and at least 2 orders:");
            foreach (var id in richClients)
            {
                Console.WriteLine(clients.First(c => c.Id == id).Name);
            }
            Console.WriteLine();

            var ordersByMonth = orders.GroupBy(o => new { o.Date.Year, o.Date.Month }).Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count(),
                Total = g.Sum(o => o.Amount)
            });
            Console.WriteLine("Orders by month:");
            foreach (var m in ordersByMonth)
            {
                Console.WriteLine($"{m.Year}-{m.Month:D2}: Count = {m.Count}, Total = {m.Total}");
            }
        }
    }
}