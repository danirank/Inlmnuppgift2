using KallesLivs.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KallesLivs.Customers
{
    public class Cart
    {
        public decimal TotalPrice { get; set; }

        Dictionary<int, int> productQuantities = new Dictionary<int, int>();
        public Cart()
        {
            _cart = new List<Product>();
            TotalPrice = 0;
        }

        private List<Product> _cart;
        public List<Product> CartItems
        {
            get { return _cart; }
        }
        public void ShowCart()
        {
            if (_cart.Count == 0)
            {
                Console.WriteLine("Your cart is empty.");
                return;
            }
            Console.WriteLine("Your cart contains:");
            foreach (var product in _cart)
            {
                Console.WriteLine(product.ToString()+" " + "Quantity: " + productQuantities[product.Id]);
            }
            int totalItems = productQuantities.Values.Sum();
            Console.WriteLine($"Number of Items: {totalItems}, Total price: {TotalPrice:C}");
        }
        public void AddToCart(int productId, List<Product> productCatalog)
        {
            if (productId == 0) return;
            Product productToAdd = productCatalog.FirstOrDefault(p => p.Id == productId);

            if (productToAdd != null)
            {
                if (_cart.Contains(productToAdd))
                {
                    productQuantities[productToAdd.Id] = productQuantities.GetValueOrDefault(productToAdd.Id, 1) + 1;
                    TotalPrice += productToAdd.Price;

                    Console.WriteLine($"Added one more {productToAdd.Name} to cart ");
                    
                    return;
                } else
                {
                    productQuantities[productToAdd.Id] = productQuantities.GetValueOrDefault(productToAdd.Id, 1);
                    _cart.Add(productToAdd);
                    TotalPrice += productToAdd.Price;
                    Console.WriteLine($"{productToAdd.Name} has been added to your cart.");
                }
                
            }
            else
            {
                Console.WriteLine("Product not found.");
            }
           
        }
        public void RemoveFromCart()
        {
            Console.WriteLine("Press the corresponind Id to remove item from cart or 0 to return to menu");
            int productId;
            while (!int.TryParse(Console.ReadLine(), out productId) || !_cart.Any(p => p.Id == productId))
            {
                Console.WriteLine("Invalid input. Please enter a valid product Id.");
            }

            Product productToRemove = _cart.FirstOrDefault(p => p.Id == productId);
            if (productToRemove != null)
            {
                if (productQuantities[productToRemove.Id] > 1)
                {
                    productQuantities[productToRemove.Id]--;
                    TotalPrice -= productToRemove.Price;
                    Console.WriteLine($"Removed one {productToRemove.Name} from cart.");
                }
                else
                {
                    _cart.Remove(productToRemove);
                    productQuantities.Remove(productToRemove.Id);
                    TotalPrice -= productToRemove.Price;
                    Console.WriteLine($"{productToRemove.Name} has been removed from your cart.");
                }
            }
            else
            {
                Console.WriteLine("Product not found in cart.");
            }


        }
        public void ClearCart()
        {
            _cart.Clear();
            _cart = new List<Product>();
            TotalPrice = 0;
        } 
        public int NumberOfItemsInCart() => _cart.Count;

        public decimal TotalPriceAfterChangedCurrency()
        {
            TotalPrice = 0;
            foreach (var item in _cart)
            {
                item.Price = item.BasePrice;
                TotalPrice += item.Price;
            }
            return TotalPrice;
        }
    }
}
