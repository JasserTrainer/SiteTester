using System;
using System.Collections.Generic;

namespace SiteTester.Models
{
    public partial class TestResult
    {
        public int TestReultId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int? TestId { get; set; }
    }
}
