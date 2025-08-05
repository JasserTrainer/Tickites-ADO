using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MarketStore.Models
{
    public partial class Category
    {
        public Category()
        {
            Products = new HashSet<Products>();
            Store = new HashSet<Store>();
        }

        public int CategoryId { get; set; }
        public string Name { get; set; }

        public virtual ICollection<Products> Products { get; set; }
        public virtual ICollection<Store> Store { get; set; }
    }
}
