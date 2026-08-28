using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Inheritance
{
    public abstract class Unit
    {
        public int Id { get; set; } = 0;
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; } = 0;
    }
}
