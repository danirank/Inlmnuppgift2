using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KallesLivs.Products;
namespace KallesLivs.Customers
{
    public enum MemberLevel { Basic, Bronze, Silver, Gold }
    public class Customer
    {
        private static int _IdCounter = 1;
        public int Id { get;  set; } 
        public string Name { get; private set; }
        public string Password { get; private set; }

        public decimal TotalPurchases { get; set; }
        public MemberLevel Level { get; set; }

        public Cart Cart { get; private set; } = new Cart();
        public Customer()
        {
            
        }
        //Konstruktor vid hämtning från DB (txt)
        public Customer(int id, string name, string password, decimal totalPurchases, MemberLevel level)
        {
            Id = id;
            Name = name;
            Password = password;
            TotalPurchases = totalPurchases;
            Level = level;
            

        }
        //Konstruktor vid ny kund
        public Customer(string name, string password, decimal totalPurchases)
        {
            Name = name;
            Password = password;
            TotalPurchases = totalPurchases;
            Level = MemberLevel.Basic;
            Id = _IdCounter++;
            
        }

        //Hämtar max ID från kunder i DB soch sätter _idCounter till nästa 
        public static void InitializeIdCounter(List<Customer> existing)
        {
            var maxId = (existing != null && existing.Any()) ? existing.Max(c => c.Id) : 0;
            _IdCounter = Math.Max(_IdCounter, maxId + 1);
        }


        public override string ToString() => $"Customer: {Name}, Member level {Level}, Cart Total: {Cart.TotalPrice:C}\n";

        public virtual decimal CalculateDiscount( decimal totalAmount)
        {
            return totalAmount;
        }

       
    }
}
