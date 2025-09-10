using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator
{
    public class GiftWrapDecorator : IOrder
    {
        private readonly IOrder _order;
        private readonly decimal _wrapCost = 50; // Gift wrap adds ₹50

        public GiftWrapDecorator(IOrder order)
        {
            _order = order;
        }

        public string GetDescription()
        {
            return _order.GetDescription() + " + Gift Wrap";
        }

        public decimal GetCost()
        {
            return _order.GetCost() + _wrapCost;
        }
    }
}
