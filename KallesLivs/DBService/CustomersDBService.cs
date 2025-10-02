using KallesLivs.Customers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KallesLivs.DBService
{
    public class CustomersDBService
    {

        public static Customer? Load(string searchName)
        {

            var path = "Data/CustomersDB.txt";
            if (!File.Exists(path))
            {
                Console.WriteLine("Saknar fil: " + path);
                return null;
            }

            using var reader = new StreamReader(path, Encoding.UTF8);
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var values = line.Split(',',5,StringSplitOptions.TrimEntries);
                if (values.Length != 5) continue;

                int id = int.TryParse(values[0].Trim(), out var parsedId) ? parsedId : 0;
                var name = values[1].Trim();
                var password = values[2].Trim();
                var level = values[3].Trim();
                var totalPurchases = decimal.TryParse(
                    values[4].Trim(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out var total
                ) ? total : 0m;

                if (!name.Equals(searchName)) continue;
                
               Customer? customer = level switch
                {
                    "Basic" => new Customer(id, name, password, totalPurchases, MemberLevel.Basic),
                    "Bronze" => new BronzeCustomer(id, name, password, totalPurchases, MemberLevel.Bronze),
                    "Silver" => new SilverCustomer(id, name, password, totalPurchases, MemberLevel.Silver),
                    "Gold" => new GoldCustomer(id, name, password, totalPurchases, MemberLevel.Gold),
                    _ => null
                };
                return customer;
            }

            return null;
        }



        public static List<Customer> LoadAll()
        {
            var path = "Data/CustomersDB.txt";

            var customers = new List<Customer>();
            if (!File.Exists(path))
            {
                Console.WriteLine("Saknar fil: " + path);
                return customers;
            }

            using var reader = new StreamReader(path, Encoding.UTF8);
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var values = line.Split(',', 5);
                if (values.Length != 5) continue;

                int id = int.TryParse(values[0].Trim(), out var parsedId) ? parsedId : 0;
                var name = values[1].Trim();
                var password = values[2].Trim();
                var level = values[3].Trim();
                var totalPurchases = decimal.TryParse(
                    values[4].Trim(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out var total
                ) ? total : 0m;

                var customer = level switch
                {
                    "Basic" => new Customer(id, name, password, totalPurchases, MemberLevel.Basic),
                    "Bronze" => new BronzeCustomer(id, name, password, totalPurchases, MemberLevel.Bronze),
                    "Silver" => new SilverCustomer(id, name, password, totalPurchases, MemberLevel.Silver),
                    "Gold" => new GoldCustomer(id, name, password, totalPurchases, MemberLevel.Gold),
                    _ => null
                };

                if (customer != null) customers.Add(customer);
            }

            return customers;
        }


        public static void Save(Customer customer)
        {
            var path = "Data/CustomersDB.txt";

            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            // 1) Läs in befintliga kunder
            var customers = File.Exists(path) ? LoadAll() : new List<Customer>();

            // 2) Ersätt om samma Id finns, annars lägg till
            var idx = customers.FindIndex(c => c.Id == customer.Id);
            if (idx >= 0) customers[idx] = customer;
            else customers.Add(customer);

            // 3) Skriv över hela filen (nu när vi har full lista)
            using var writer = new StreamWriter(path, false, Encoding.UTF8);
            foreach (var c in customers)
            {
                writer.WriteLine($"{c.Id}, {c.Name}, {c.Password}, {c.Level}, {c.TotalPurchases.ToString("F2", CultureInfo.InvariantCulture)}");
            }
        }



    }
}
