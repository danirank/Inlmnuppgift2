using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KallesLivs.Customers
{
   public class GoldCustomer : Customer
    {
        //Konstruktor vid hämtning från DB (txt)
        public GoldCustomer(int id, string name, string password, decimal totalPurchases, MemberLevel level) : base(id, name, password, totalPurchases, level)
        {

        }

        public override decimal CalculateDiscount(decimal totalAmount)
        {
            return totalAmount * 0.85m;
        }
    }
}
