using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MarketStore.Models
{
    public partial class PaymentMethod
    {
        public PaymentMethod()
        {
            Sailing = new HashSet<Sailing>();
        }

        public int PaymentMethodId { get; set; }
        public string Visanumber { get; set; }
        public int? Code { get; set; }
        public double? Balance { get; set; }
        public DateTime? Expire { get; set; }
        public int? UserId { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public virtual User User { get; set; }
        public virtual ICollection<Sailing> Sailing { get; set; }
    }
}
