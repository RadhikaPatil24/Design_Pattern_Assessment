using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_prob9.Model
{
    public class Order
    {
        public int Id { get; set; }
        public string Items { get; set; }   // Comma separated
        public decimal Total { get; set; }
    }

}
