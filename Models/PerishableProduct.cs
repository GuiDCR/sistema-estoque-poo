using System;
using System.Collections.Generic;
using System.Text;

namespace StockManager.Models
{
    public class PerishableProduct : Product
    {
        public string BatchCode { get; private set; }
        public DateOnly ExpirationDate { get; private set; }
        public DateOnly ProductionDate { get; private set; }
        public PerishableProduct(string batchCode, DateOnly expDate, DateOnly mfgDate, string code, string name,
            decimal salePrice, decimal costPrice) : base(code, name, salePrice, costPrice)
        {
            
        }
    }
}
