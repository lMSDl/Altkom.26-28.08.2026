using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Inheritance
{
    public class LargeCompany : SmallCompany
    {
        public string CoOwner { get; set; } = string.Empty;
        public int NumberOfDepartments { get; set; } = 0;
    }
}
