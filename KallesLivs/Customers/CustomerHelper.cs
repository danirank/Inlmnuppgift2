using KallesLivs.DBService;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
namespace KallesLivs.Customers
{
    public class CustomerHelper
    {
        
        //public List<Customer> Customers { get; set; } = CustomersDBService.Load();

        
        
        private (string, string) SetUserNameAndPassword()
        {
            Console.Write("Enter username: ");
            string name = Console.ReadLine();

            while (true)
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Username cannot be empty. Please enter a valid username.");
                    Console.Write("Enter username: ");
                    name = Console.ReadLine();
                    continue;

                }
                else if (CustomersDBService.Load(name) != null)
                {
                    Console.WriteLine("Username already exists. Please choose a different username.");
                    Console.Write("Enter username: ");
                    name = Console.ReadLine();
                    continue;
                }


                break;

            }



            Console.Write("Enter password:");
            string password = Console.ReadLine();
            return (name, password);
        }
        public Customer CreateNewCustomer()
        {
            //Hämtar id
            var all = CustomersDBService.LoadAll();
            Customer.InitializeIdCounter(all);

            var (name, password) = SetUserNameAndPassword();
            Customer c = new Customer(name, password,0);
            Console.WriteLine($"Account created successfully. Welcome, {c.Name}!");
            CustomersDBService.Save(c);
            PressAnyKeyToContinue();
            return c;

        }

        //Log in existing customer
        public Customer LogIn()
        {

            Console.Clear();
            Console.WriteLine("===Log in===\n");
            Console.Write("Enter username: ");
            string name = Console.ReadLine();
            var customer = CustomersDBService.Load(name); 
            if (customer != null)
            {
                int attempts = 3;
                while (attempts > 0)
                {
                    Console.Write("Enter password: ");
                    string password = Console.ReadLine();

                    if (password == customer.Password)
                    {
                        Console.WriteLine($"Welcome back, {customer.Name}!");
                        PressAnyKeyToContinue();
                        return customer;
                    }
                    else
                    {
                        attempts--;
                        Console.WriteLine($"Invalid password. Please try again. ({attempts} left)");
                        if (attempts == 0)
                        {
                            Console.WriteLine("Too many failed attempts. Returning to main menu.");
                            PressAnyKeyToContinue();
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("Username does not exist. Please try again or create a new account.");
                PressAnyKeyToContinue();
            }

            return null;
        }

       
        //Show customer profile
        public void ShowCustomerProfile(Customer customer)
        {
            Console.Clear();
            Console.WriteLine("=== Customer Profile ===");
            Console.WriteLine($"Name: {customer.Name}");
            Console.WriteLine($"Member Level: {customer.Level}");
            Console.WriteLine($"Total Purchases: {customer.TotalPurchases:C}");
            PressAnyKeyToContinue();
        }
        public void PressAnyKeyToContinue()
        {
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        public Customer UpdateMemberLevel(Customer c)
        {
            Customer upgraded = new();

            upgraded = c.TotalPurchases switch
            {
                > 5000 => new GoldCustomer(c.Id, c.Name, c.Password, c.TotalPurchases, MemberLevel.Gold),
                > 3000 => new SilverCustomer(c.Id, c.Name, c.Password, c.TotalPurchases, MemberLevel.Silver),
                > 1000 => new BronzeCustomer(c.Id, c.Name, c.Password, c.TotalPurchases, MemberLevel.Bronze),
                _ => upgraded = c
            };

            if (upgraded.GetType() != c.GetType())
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Congratulations! Your memberlevel has been upgraded to {upgraded.Level}");
                Console.ForegroundColor = ConsoleColor.Gray;
                CustomersDBService.Save(upgraded);
               upgraded = CustomersDBService.Load(upgraded.Name);
            }
            return upgraded;
        }
    }
}
