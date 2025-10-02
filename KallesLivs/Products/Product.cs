using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KallesLivs.Products
{
    //Kan göras om till Basklass om tid finns
    public enum ProductCategory {Fruit, Meat, Snack, Beverage }


    public class Product
    {
      private static int _IdCounter = 1;
      public int Id { get; private set; }  
      public string Name { get; set; }
      public decimal Price { get; set; }
      public decimal BasePrice { get; set; }

        public  ProductCategory Category { get; set; }

        public Product(string name, decimal price, ProductCategory category)
        {
            Name = name;
            Price = price;
            BasePrice = price;
            Category = category;
            Id = _IdCounter;
            _IdCounter++;
            

        }

        public override string ToString() => $"[{Id}]. {Name} - {Category} - {Price:C}";



    }
}
