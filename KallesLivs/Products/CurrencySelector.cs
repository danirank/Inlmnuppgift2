using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KallesLivs.Products;

namespace KallesLivs.Products
{
    public class CurrencySelector
    {
        public List<string> Currencys = new List<string>
        {
            {"SEK"},
            {"USD"},
            {"GBP"}
            
        };

        public string SelectedCurrency { get; private set; } = "SEK";
        
        //public Dictionary <string , CultureInfo> currencyFormat = new Dictionary<string, CultureInfo>
        //{
        //    {"SEK", new CultureInfo("sv-SE") },
        //    {"USD", new CultureInfo("en-US") },
        //    {"EUR", new CultureInfo("fr-FR") },
        //    {"GBP", new CultureInfo("en-GB") }
        //};

        public string SelectCurrency()
        {
            Console.WriteLine("Select a currency:");
            for (int i = 0; i < Currencys.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {Currencys[i]}");
            }
            Console.Write("Enter the number corresponding to your choice: ");
            string input = Console.ReadLine();
            int selectedIndex;
            while (!int.TryParse(input, out selectedIndex) || selectedIndex < 1 || selectedIndex > Currencys.Count)
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
                input = Console.ReadLine();
            }
            SelectedCurrency = Currencys[selectedIndex - 1];

            return SelectedCurrency;
        }
        
        public void CalculatePrices(string currency, List<Product> products)
        {
            foreach (var product in products)
            {
                switch (currency)
                {
                    case "SEK":
                        product.Price = product.BasePrice;
                        break;
                    case "USD":
                        product.Price = Math.Round(product.Price * 0.1m, 2);
                        break;
                    case "GBP":
                        product.Price = Math.Round(product.Price * 0.09m, 2);
                        break;
                    default:
                        product.Price = product.Price;
                        break;
                }
            }
        }

        public void ChangeCurrencyCultureAndCalculateNewPrices(string selectedCurrency, List<Product> products)
        {
            
            if (selectedCurrency != null)
            {
                switch (selectedCurrency)
                {
                    case "SEK":
                        Console.WriteLine("Currency changed to SEK (Swedish Krona). Prices will be displayed in SEK.");
                        CultureInfo.CurrentCulture = new CultureInfo("sv-SE");
                        CalculatePrices(selectedCurrency, products);
                        break;
                    case "USD":
                        Console.WriteLine("Currency changed to USD (US Dollar). Prices will be displayed in USD.");
                        CultureInfo.CurrentCulture = new CultureInfo("en-US");
                        CalculatePrices(selectedCurrency, products);

                        break;
                    case "GBP":
                        Console.WriteLine("Currency changed to GBP (GBP). Prices will be displayed in GBP.");
                        CultureInfo.CurrentCulture = new CultureInfo("en-GB");
                        CalculatePrices(selectedCurrency, products);

                        break;
                    default:
                        break;
                }
            }


            
        }
    }
}
