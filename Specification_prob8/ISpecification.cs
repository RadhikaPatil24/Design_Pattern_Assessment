using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Specification_prob8
{
    public interface ISpecification<T>
    {
       // bool IsSatisfiedBy(T item);
        IQueryable<T> Apply(IQueryable<T> query);
    }

}
