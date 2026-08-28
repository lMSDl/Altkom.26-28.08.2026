using System;
using System.Collections.Generic;

namespace DAL.DatabaseFirst.Models;

public partial class Person
{
    public int Id { get; set; }

    public string? FirstName { get; set; }

    public string LastName { get; set; } = null!;

    public decimal? Pesel { get; set; }

    public int? AddressId { get; set; }

    public virtual Address? Address { get; set; }
}
