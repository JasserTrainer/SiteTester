using System;
using System.Collections.Generic;

namespace SiteTester.Models
{
    public partial class Test
    {
        public int TestId { get; set; }
        public int? SiteId { get; set; }
        public int? UserId { get; set; }
        public DateTime? TestDateTime { get; set; }
        public string? Notes { get; set; }
    }
}
