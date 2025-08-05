using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MarketStore.Models
{
    public partial class Sailing
    {
        public int SailingId { get; set; }
        public DateTime? SaleDate { get; set; }
        public double? Revenue { get; set; }
        public int? PaymentId { get; set; }
        public int? CartId { get; set; }
        public double? TotalPrice { get; set; }
        public string OrderCode { get; set; }

        public virtual Cart Cart { get; set; }
        public virtual PaymentMethod Payment { get; set; }
    }
}
