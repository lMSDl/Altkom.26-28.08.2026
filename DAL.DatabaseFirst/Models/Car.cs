using System;
using System.Collections.Generic;

namespace DAL.DatabaseFirst.Models;

public partial class Car
{
    public int Id { get; set; }

    public string Model { get; set; } = null!;

    public int? OwnerId { get; set; }

    public virtual Owner? Owner { get; set; }

    public virtual Registration? Registration { get; set; }

    public virtual ICollection<Driver> Drivers { get; set; } = new List<Driver>();
}
