using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MarketStore.Models
{
    public partial class Store
    {
        public Store()
        {
            Products = new HashSet<Products>();
        }

        public int StoreId { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public int? CategoryId { get; set; }

        public virtual Category Category { get; set; }
        public virtual ICollection<Products> Products { get; set; }
    }
}
