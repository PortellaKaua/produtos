using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
namespace Course.Entities
{
    internal class UsedProduct : Product
    {

        public DateTime ManufactureDate { get; set; }

        public UsedProduct() { }

        public UsedProduct(string name, double price, DateTime manufactoreDate) 
            :base (name,price)         {
          ManufactureDate = manufactoreDate;
        }

        public override string PriceTag() 
        {
            return Name
                  + "( used ) $"
                  + Price.ToString("F2", CultureInfo.InvariantCulture)
                  + " ( Manufactore date: "
                  + ManufactureDate.ToString("dd/ MM/ yyyy")
                  + " )";
        }
    }
}
