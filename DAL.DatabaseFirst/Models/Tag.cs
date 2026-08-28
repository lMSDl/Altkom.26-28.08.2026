using System;
using System.Collections.Generic;

namespace DAL.DatabaseFirst.Models;

public partial class Tag
{
    public string Value { get; set; } = null!;

    public DateTime Time { get; set; }
}
