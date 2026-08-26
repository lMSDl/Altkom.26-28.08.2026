using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    //[Keyless]
    public class Tag
    {
        public string Value { get; set; } = string.Empty;
    }
}
