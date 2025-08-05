using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MarketStore.Models
{
    public partial class WishListItem
    {
        public int WishListItemId { get; set; }
        public int? WishListId { get; set; }
        public int? TickitesId { get; set; }

        public virtual Products Tickites { get; set; }
        public virtual WishList WishList { get; set; }
    }
}
