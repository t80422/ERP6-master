using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.ViewModels.Out
{
    public class BatchPrintVM
    {
        public string CusId { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string StartOrderNo { get; set; }
        public string EndOrderNo { get; set; }
        public bool IsTaxIncluded { get; set; } = true;
        public bool IsTaxExcluded { get; set; } = true;
        public string FormType { get; set; } = "1";
        public List<SalespersonCheckboxVM> Salespersons { get; set; }

        public class SalespersonCheckboxVM
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public bool IsChecked { get; set; }
        }
    }
}
