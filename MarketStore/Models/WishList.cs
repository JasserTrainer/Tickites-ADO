using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MarketStore.Models
{
    public partial class WishList
    {
        public WishList()
        {
            WishListItem = new HashSet<WishListItem>();
        }

        public int WishListId { get; set; }
        public int? OwnerId { get; set; }

        public virtual User Owner { get; set; }
        public virtual ICollection<WishListItem> WishListItem { get; set; }
    }
}
