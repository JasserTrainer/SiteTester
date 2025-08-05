using System;
using System.Collections.Generic;

namespace SiteTester.Models
{
    public partial class User
    {
        public User()
        {
            Sites = new HashSet<Site>();
        }

        public int UserId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Phone { get; set; }
        public string? Key { get; set; }
        public string? Iv { get; set; }
        public bool? IsLoggedIn { get; set; }

        public virtual ICollection<Site> Sites { get; set; }
    }
}
