using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy_prob6
{
    public interface IDiscountStrategy
    {
        decimal ApplyDiscount(decimal price);
    }
}
