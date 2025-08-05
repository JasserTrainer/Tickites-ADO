using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MarketStore.Models
{
    public class MultiClassCartCoupn
    {
        public User users { get; set; }
        public Cart cart { get; set; }
        public CartItem items { get; set; }
        public Products Products { get; set; }
    }
}
