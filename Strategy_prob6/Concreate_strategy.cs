using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy_prob6
{
    // Step 2: Concrete Strategies
    public class FestivalDiscount : IDiscountStrategy
    {
        public decimal ApplyDiscount(decimal price)
        {
            return price - (price * 0.10m); // 10% discount
        }
    }

    public class RegularDiscount : IDiscountStrategy
    {
        public decimal ApplyDiscount(decimal price)
        {
            return price - (price * 0.05m); // 5% discount
        }
    }
}
