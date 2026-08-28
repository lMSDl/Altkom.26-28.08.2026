using System;
using System.Collections.Generic;

namespace DAL.DatabaseFirst.Models;

public partial class YearReport
{
    public int Id { get; set; }

    public DateTime DateTime { get; set; }

    public string Title { get; set; } = null!;

    public string Author { get; set; } = null!;

    public int Year { get; set; }
}
