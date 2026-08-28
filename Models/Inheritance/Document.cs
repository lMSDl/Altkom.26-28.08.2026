using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Inheritance
{
    public abstract class Document
    {
        public int Id { get; set; } = 0;
        public DateTime DateTime { get; set; } = DateTime.Now;
    }
}
