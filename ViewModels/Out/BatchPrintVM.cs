using System.Collections.Generic;

namespace ERP6.ViewModels.Out
{
    public class BatchPrintVM
    {
        public string StartCusId { get; set; }
        public string EndCusId { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string StartOrderNo { get; set; }
        public string EndOrderNo { get; set; }
        public bool IsTaxIncluded { get; set; } = true;
        public bool IsTaxExcluded { get; set; } = true;
        public string FormType { get; set; } = "1";
        public List<AreaCheckboxVM> Areas { get; set; }

        public class AreaCheckboxVM
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public bool IsChecked { get; set; }
        }
    }
}