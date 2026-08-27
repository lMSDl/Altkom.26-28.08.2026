using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Relations
{
    public class Owner
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Car> Cars { get; set; }
    }
}
