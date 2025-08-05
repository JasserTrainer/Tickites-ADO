using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MarketStore.Models
{
    public partial class User2
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public string Phone { get; set; }
        public int? Age { get; set; }
        public string Password { get; set; }
        public int? RoleId { get; set; }
        public string Email { get; set; }

        public virtual Role Role { get; set; }
    }
}
