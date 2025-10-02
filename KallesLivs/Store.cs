using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KallesLivs.Products;
using KallesLivs.Customers;
namespace KallesLivs
{
    public class Store
    {
      
         public List <Product> Products = new List<Product> {
                // Fruit
                new Product("Apple", 5, ProductCategory.Fruit),
                new Product("Banana", 4, ProductCategory.Fruit),
                new Product("Orange", 6, ProductCategory.Fruit),
                new Product("Pear", 7, ProductCategory.Fruit),
                new Product("Grapes", 12, ProductCategory.Fruit),

                // Meat
                new Product("Chicken Breast", 45, ProductCategory.Meat),
                new Product("Pork Chop", 50, ProductCategory.Meat),
                new Product("Beef Steak", 80, ProductCategory.Meat),
                new Product("Lamb Ribs", 90, ProductCategory.Meat),
                new Product("Bacon", 35, ProductCategory.Meat),

                // Snack
                new Product("Chocolate Bar", 15, ProductCategory.Snack),
                new Product("Chips", 20, ProductCategory.Snack),
                new Product("Candy Mix", 25, ProductCategory.Snack),
                new Product("Popcorn", 18, ProductCategory.Snack),
                new Product("Granola Bar", 12, ProductCategory.Snack),

                // Beverage
                new Product("Water", 10, ProductCategory.Beverage),
                new Product("Soda", 15, ProductCategory.Beverage),
                new Product("Orange Juice", 25, ProductCategory.Beverage),
                new Product("Coffee", 30, ProductCategory.Beverage),
                new Product("Energy Drink", 28, ProductCategory.Beverage)
            };

     
        private void LogInMenu()
        {
            Console.WriteLine("Welcome to Kalles livs. Please Log in or create new account");
            Console.WriteLine("[1] Log in");
            Console.WriteLine("[2] Create new account");
            Console.WriteLine("[3] Quit");
            Console.Write("Enter your choice (1, 2 or 3): ");
            
        }
        public (Customer,bool) LogInOrCreateNewCustomer(bool logInMenuActive, bool runStore)
        {
            Customer activeCustomer = new Customer();
            
            CustomerHelper customerHelper = new CustomerHelper();
            while (logInMenuActive)
            {
               
            Console.Clear();

            LogInMenu();
            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    activeCustomer = customerHelper.LogIn();
                    if (activeCustomer != null)
                    {
                        logInMenuActive = false;
                    }
                    break;
                case "2":
                    activeCustomer = customerHelper.CreateNewCustomer();
                    logInMenuActive = false;
                    break;
                case "3":
                   Console.WriteLine("Exiting the application. Goodbye!");
                        PressAnyKeyToContinue();
                        logInMenuActive = false;
                        runStore = false;
                break;
                    default:
                    Console.WriteLine("Invalid input. Please enter 1, 2 or 3.");
                    break;

            }
            }
            return (activeCustomer,runStore);
        }
        public void ShoppingMenu(Customer customer)
        {
            
            Console.WriteLine($"Welcome to Kalles livs, {customer.Name}! Enjoy the shopping\n");
            Console.WriteLine("Please choose an option:");
            Console.WriteLine("[1] Shop by all products");
            Console.WriteLine("[2] Search products by category");
            Console.WriteLine("[3] Search products by name");
            Console.WriteLine("[4] View and remove from Cart");
            Console.WriteLine("[5] Clear Cart");
            Console.WriteLine("[6] Checkout");
            Console.WriteLine("[7] Change Currency");
            Console.WriteLine("[8] Show customer profile");
            Console.WriteLine("[9] Log out");
            Console.Write("Enter your choice (1-9): \n");
            
        }
        public void PressAnyKeyToContinue() 
        {             
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
