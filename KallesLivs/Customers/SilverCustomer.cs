using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KallesLivs.Customers
{
    public class SilverCustomer : Customer
    {
        //Konstruktor vid hämtning från DB (txt)
        public SilverCustomer(int id, string name, string password, decimal totalPurchases, MemberLevel level) : base(id, name, password, totalPurchases, level)
        {

        }

        public override decimal CalculateDiscount(decimal totalAmount)
        {
            return totalAmount * 0.90m;
        }

    }
}
