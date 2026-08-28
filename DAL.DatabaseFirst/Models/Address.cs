using System;
using System.Collections.Generic;

namespace DAL.DatabaseFirst.Models;

public partial class Address
{
    public int Id { get; set; }

    public string? Street { get; set; }

    public string? City { get; set; }

    public string? PostalCode { get; set; }

    public virtual ICollection<Person> People { get; set; } = new List<Person>();
}
