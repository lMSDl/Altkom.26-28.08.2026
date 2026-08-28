using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Inheritance
{
    public class SmallCompany : AbstractCompany
    {
        public string Owner { get; set; } = string.Empty;
        public int NumberOfEmployees { get; set; } = 0;
    }
}
