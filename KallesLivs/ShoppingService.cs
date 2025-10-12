using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KallesLivs.Customers;
using KallesLivs.DBService;
using KallesLivs.Products;

namespace KallesLivs
{
    public class ShoppingService
    {
        public Customer ActiveCustomer { get; private set; }
        public Store Store { get; private set; }

        public CustomerHelper CustomerHelper = new CustomerHelper();

        public CurrencySelector CurrencySelector = new CurrencySelector();

        public ShoppingService(Store store, Customer customer)
        {
                       Store = store;
            ActiveCustomer = customer;
        }

     

        //1 Shop all products
        public void ShowAllProductsAndAddToCart()
        {
            ShowAllProducts();

            //Console.Write("Enter the number of the product to add to cart, or 0 to return: ");


            string input="";
             
            while (input!= "0")
            {
                Console.Write("Enter the number of the product to add to cart, or 0 to return: ");
                input = Console.ReadLine();


                int selectedProductId;
                // Validate id input
                while (!int.TryParse(input, out selectedProductId) || (selectedProductId < 0 || selectedProductId > Store.Products.Count))
                {
                    Console.WriteLine("Invalid input. Please enter a valid product number or 0 to return.");
                    input = Console.ReadLine();
                }

                ActiveCustomer.Cart.AddToCart(selectedProductId, Store.Products);
                

            }

            Store.PressAnyKeyToContinue();

        }

        // 2 Search by category
        public void SearchByCategoryAndAddToCart()
        {
            Console.Clear();
            Console.WriteLine("Select a category to filter by:");
            var categories = Enum.GetValues(typeof(ProductCategory)).Cast<ProductCategory>().ToList();
            for (int i = 0; i < categories.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {categories[i]}");
            }
            Console.WriteLine("[0] Return to previous menu");
            Console.Write("Enter your choice: ");
            string input = Console.ReadLine();
            int selectedCategoryIndex;
            while (!int.TryParse(input, out selectedCategoryIndex) || (selectedCategoryIndex < 0 || selectedCategoryIndex > categories.Count))
            {
                Console.WriteLine("Invalid input. Please enter a valid category number or 0 to return.");
                input = Console.ReadLine();
            }
            if (selectedCategoryIndex == 0)
            {
                return; 
            }
            ProductCategory selectedCategory = categories[selectedCategoryIndex - 1];
            var filteredProducts = Store.Products.Where(p => p.Category == selectedCategory).ToList();
            if (filteredProducts.Count == 0)
            {
                Console.WriteLine($"No products found in category {selectedCategory}.");
                Store.PressAnyKeyToContinue();
                return;
            }
            Console.Clear();
            Console.WriteLine($"Products in category {selectedCategory}:");
            foreach (var product in filteredProducts)
            {
                Console.WriteLine(product.ToString());
            }
            Console.WriteLine("[0] Return to previous menu");
            
            input = "";
            while (input != "0")
            {
                Console.Write("Enter the number of the product to add to cart, or 0 to return: ");
                input = Console.ReadLine();

                int selectedProductId;
                while (!int.TryParse(input, out selectedProductId) || (selectedProductId < 0 ))
                {
                    Console.WriteLine("Invalid input. Please enter a valid product number or 0 to return.");
                    input = Console.ReadLine();
                }
                ActiveCustomer.Cart.AddToCart(selectedProductId, Store.Products);
                
            }
            Store.PressAnyKeyToContinue();
        }

        // 3 Search by name
        public void SearchByNameAndAddToCart()
        {
            Console.Clear();
            Console.Write("Enter product name to search: ");
            string input = Console.ReadLine().ToLower();

            //Linq
            var matchingProducts = from Product in Store.Products where Product.Name.ToLower().Contains(input) select Product;
            //var matchingProducts = Store.Products.Where(p => p.Name.ToLower().Contains(input)).ToList();
            if (matchingProducts.Count() == 0) //Om lAmbad express ändra till .Count
            {
                Console.WriteLine("No products found matching your search.");
                Store.PressAnyKeyToContinue();
                return;
            }
            Console.WriteLine("Matching products:");
            foreach (var product in matchingProducts)
            {
                Console.WriteLine(product.ToString());
            }
            Console.WriteLine("[0] Return to previous menu");
           
            while (input != "0")
            {
                Console.Write("Enter the number of the product to add to cart, or 0 to return: ");
                input = Console.ReadLine();
                int selectedProductId;
                while (!int.TryParse(input, out selectedProductId) || (selectedProductId < 0))
                {
                    Console.WriteLine("Invalid input. Please enter a valid product number or 0 to return.");
                    input = Console.ReadLine();
                }
                ActiveCustomer.Cart.AddToCart(selectedProductId, Store.Products);
                
            }
        }


        // 4 View an remove from cart
        public void ViewAndRemoveFromCart()
        {
            Console.Clear();
            ActiveCustomer.Cart.ShowCart();
            if (ActiveCustomer.Cart.CartItems.Count == 0)
            {
                Store.PressAnyKeyToContinue();
                return;
            }


            ActiveCustomer.Cart.RemoveFromCart();

            Store.PressAnyKeyToContinue();


        }

        // 5 Clear cart
        public void ClearCart()
        {
            Console.Clear();
            ActiveCustomer.Cart.ClearCart();
            Console.WriteLine("Your cart has been cleared.");
            Store.PressAnyKeyToContinue();
        }


        // 6 Checkout
        public Customer Checkout()
        {
            Console.Clear();
            if (ActiveCustomer.Cart.CartItems.Count == 0)
            {
                Console.WriteLine("Your cart is empty. Please add items to your cart before checking out.");
                Store.PressAnyKeyToContinue();
                return ActiveCustomer;
            }
            decimal totalPrice = ActiveCustomer.Cart.TotalPrice;

            ActiveCustomer.Cart.ShowCart();

            //Ändra tillbaka till SEK innnan spara till txt (för att inte blanda valutor i DB
            if (CurrencySelector.SelectedCurrency != "SEK")
            {
                
                CurrencySelector.ChangeCurrencyCultureAndCalculateNewPrices("SEK", Store.Products);
                
                totalPrice = ActiveCustomer.Cart.TotalPriceAfterChangedCurrency();
            }

            decimal priceAfterDiscount = ActiveCustomer.CalculateDiscount(totalPrice);
            Console.WriteLine();
            Console.WriteLine("=== Checkout ===");
            Console.WriteLine($"Price in SEK after discount: {priceAfterDiscount:C}");
            Console.Write("Do you want to proceed to checkout? (y/n): ");
            string input = Console.ReadLine().ToLower();
            if (input == "y")
            {   
               
                ActiveCustomer.TotalPurchases += priceAfterDiscount;
                ActiveCustomer =  CustomerHelper.UpdateMemberLevel(ActiveCustomer);

                Console.WriteLine($"Thank you for your purchase, {ActiveCustomer.Name}!");
                

                ActiveCustomer.Cart.ClearCart();
            }
            else
            {
                Console.WriteLine("Checkout cancelled. You can continue shopping.");
            }
            Store.PressAnyKeyToContinue();
            
            return ActiveCustomer;
        }

        //7 Change Currency 
        public void ChangeCurrency()
        {
            if (ActiveCustomer.Cart.CartItems.Count > 0)
            {
                Console.WriteLine("You cannot change currency while you have items in your cart. Please clear your cart or checkout first.");
                Store.PressAnyKeyToContinue();
                return;
            }

            Console.Clear();
            string selectedCurrency = CurrencySelector.SelectCurrency();
            CurrencySelector.ChangeCurrencyCultureAndCalculateNewPrices(selectedCurrency, Store.Products);
            
            Store.PressAnyKeyToContinue();
        }
       
        private void ShowAllProducts()
        {
            Console.Clear();
            Console.WriteLine("All available Products:");
            Console.WriteLine(" ---Name---Category---Price");
            for (int i = 0; i < Store.Products.Count; i++)
            {
                Console.WriteLine(Store.Products[i].ToString());
            }


        }
    }
}
