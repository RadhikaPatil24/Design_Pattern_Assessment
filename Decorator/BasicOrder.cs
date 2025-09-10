using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator
{
    public class BasicOrder : IOrder
    {
        private string _product;
        private decimal _basePrice;

        public BasicOrder(string product, decimal price)
        {
            _product = product;
            _basePrice = price;
        }

        public string GetDescription()
        {
            return $"Product: {_product}";
        }

        public decimal GetCost()
        {
            return _basePrice;
        }
    }
}
