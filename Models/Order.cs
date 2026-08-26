using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public class Order
    {
        public int Id { get; set; }
        public IEnumerable<Product> Products { get; set; }
        public DateTime OrderDate { get; }
    }
}
