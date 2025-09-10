using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Specification_prob8.Model;

namespace Specification_prob8
{
    

    public class PriceLessThanSpecification : ISpecification<Product>
    {
        private readonly decimal _price;

        public PriceLessThanSpecification(decimal price)
        {
            _price = price;
        }

        //public bool IsSatisfiedBy(Product product)
        //{
        //    return product.Price < _price;
        //}

        public IQueryable<Product> Apply(IQueryable<Product> query)
        {
            return query.Where(p => p.Price < _price);
        }
    }

}
