using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MarketStore.Models
{
    public partial class Testimonials
    {
        public int TestimonialsId { get; set; }
        public string Title { get; set; }
        public string Comment { get; set; }
        public int? UserId { get; set; }
        public bool? IsAccepted { get; set; }

        public virtual User User { get; set; }
    }
}
