using System;
using System.Collections.Generic;

namespace SiteTester.Models
{
    public partial class Site
    {
        public int SiteId { get; set; }
        public string? SiteUrl { get; set; }
        public string? Description { get; set; }
        public string? KeyWord { get; set; }
        public string? ConnectionSting { get; set; }
        public int? UserId { get; set; }

        public virtual User? User { get; set; }
    }
}
