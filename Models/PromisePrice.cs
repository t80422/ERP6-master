using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace ERP6.Models
{
    public partial class PromisePrice
    {
        public int PpNo { get; set; }
        public DateTime? AddTime { get; set; }
        public string PartNo { get; set; }
        public string CoNo { get; set; }
        public double? Price { get; set; }
    }
}
