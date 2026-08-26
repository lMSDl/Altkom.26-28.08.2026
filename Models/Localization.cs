using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Models
{
    //[PrimaryKey(nameof(Latitude), nameof(Longitude))]
    public class Localization
    {
        public float Latitude { get; set; }
        public float Longitude { get; set; }
    }
}
