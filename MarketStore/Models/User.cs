using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MarketStore.Models
{
    public partial class User
    {
        public User()
        {
            Cart = new HashSet<Cart>();
            Login = new HashSet<Login>();
            PaymentMethod = new HashSet<PaymentMethod>();
            Products = new HashSet<Products>();
            Testimonials = new HashSet<Testimonials>();
            WishList = new HashSet<WishList>();
        }

        public int UserId { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public string Phone { get; set; }
        public int? Age { get; set; }

        public virtual ICollection<Cart> Cart { get; set; }
        public virtual ICollection<Login> Login { get; set; }
        public virtual ICollection<PaymentMethod> PaymentMethod { get; set; }
        public virtual ICollection<Products> Products { get; set; }
        public virtual ICollection<Testimonials> Testimonials { get; set; }
        public virtual ICollection<WishList> WishList { get; set; }
    }
}
