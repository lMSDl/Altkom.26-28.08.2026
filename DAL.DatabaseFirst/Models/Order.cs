using System;
using System.Collections.Generic;

namespace DAL.DatabaseFirst.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateTime OrderDate { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
