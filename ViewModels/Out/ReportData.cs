using System.Collections.Generic;

namespace ERP6.ViewModels.Out
{
    public class ReportData
    {
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string OrderNo { get; set; }
        public List<ReportItem> Items { get; set; } = new List<ReportItem>();
    }
}
