using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MarketStore.Models
{
    public class UserSailingReports
    {
        public Sailing sale { get; set; }
        public Products products { get; set; }

        public Cart Cart { get; set; }
        public CartItem CartItem { get; set; }
    }
}
