using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Inheritance
{
    public class Company : AbstractCompany
    {
        public string Address { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
