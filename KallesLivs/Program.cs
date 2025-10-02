using KallesLivs.Products;
using KallesLivs.Customers;
namespace KallesLivs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Store kallesLivs = new Store();
            bool runStore = true;

            while (runStore)
            {
                Customer activeCustomer = null;

                bool logInMenuActive = true;

                (activeCustomer, runStore) = kallesLivs.LogInOrCreateNewCustomer(logInMenuActive,runStore);

                if (runStore == false)
                {
                    break;
                }   

                ShoppingService shoppingService = new ShoppingService(kallesLivs, activeCustomer);

                bool isShopping = true;

                while(isShopping)
                {
                    Console.Clear();
                    Console.WriteLine(activeCustomer.ToString());
                    kallesLivs.ShoppingMenu(activeCustomer);

                
                    string input = Console.ReadLine();

                    switch (input)
                    {
                    case "1":

                        shoppingService.ShowAllProductsAndAddToCart();
                        
                        break;
                    case "2":

                        shoppingService.SearchByCategoryAndAddToCart();
                        
                        break;

                    case "3":

                        shoppingService.SearchByNameAndAddToCart();
                        
                        break;
                    case "4":
                        shoppingService.ViewAndRemoveFromCart();
                        break;
                    case "5":

                        shoppingService.ClearCart();
                        
                        break;
                    case "6":

                       activeCustomer = shoppingService.Checkout();
                        
                        break;
                        case "7":
                            shoppingService.ChangeCurrency();
                            break;
                        case "8":

                            shoppingService.CustomerHelper.ShowCustomerProfile(activeCustomer);

                            break; 
                        case "9":
                        Console.WriteLine("Logging out...");

                        kallesLivs.PressAnyKeyToContinue();
                       
                        isShopping = false;

                            break;
                    default:
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 9.");
                        kallesLivs.PressAnyKeyToContinue();
                        break;


                }


                }
            }


        }
    }
}
