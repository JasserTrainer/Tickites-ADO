using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MarketStore.Models
{
    public partial class Role
    {
        public Role()
        {
            Login = new HashSet<Login>();
            User2 = new HashSet<User2>();
        }

        public int RoleId { get; set; }
        public string RoleName { get; set; }

        public virtual ICollection<Login> Login { get; set; }
        public virtual ICollection<User2> User2 { get; set; }
    }
}
