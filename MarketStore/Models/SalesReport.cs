using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MarketStore.Models
{
    public class SalesReport
    {
        public Products Products { get; set; }
        public User users { get; set; }
        public Sailing sales { get; set; }
    }
}
