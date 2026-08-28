using System;
using System.Collections.Generic;

namespace DAL.DatabaseFirst.Models;

public partial class Form
{
    public int Id { get; set; }

    public DateTime DateTime { get; set; }

    public string FormType { get; set; } = null!;
}
