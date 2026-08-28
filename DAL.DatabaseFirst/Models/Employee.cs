using System;
using System.Collections.Generic;

namespace DAL.DatabaseFirst.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string Position { get; set; } = null!;

    public virtual Educator? Educator { get; set; }

    public virtual Unit IdNavigation { get; set; } = null!;
}
