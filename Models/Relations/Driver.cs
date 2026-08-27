using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Relations
{
    public class Driver
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Car> Cars { get; set; }
    }
}
