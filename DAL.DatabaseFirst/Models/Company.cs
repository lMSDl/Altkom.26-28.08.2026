using System;
using System.Collections.Generic;

namespace DAL.DatabaseFirst.Models;

public partial class Company
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Type { get; set; }

    public string? Address { get; set; }

    public bool? IsActive { get; set; }

    public string? Owner { get; set; }

    public int? NumberOfEmployees { get; set; }

    public string? CoOwner { get; set; }

    public int? NumberOfDepartments { get; set; }
}
