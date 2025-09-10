using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy_prob6
{
    // Step 3: Context
    public class ShoppingCart
    {
        private readonly IDiscountStrategy _discountStrategy;

        public ShoppingCart(IDiscountStrategy discountStrategy)
        {
            _discountStrategy = discountStrategy;
        }

        public decimal CalculatePrice(decimal price)
        {
            return _discountStrategy.ApplyDiscount(price);
        }
    }

}
