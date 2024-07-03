using System.Collections.Generic;
using X.PagedList;

namespace ERP6.ViewModels.Out
{
    public class AddDetailViewModel
    {
        public string OutNo { get; set; }
        public string CoNo { get; set; }
        public int Serno { get; set; }
        public string PartNo { get; set; }
        public double? Qty { get; set; }
        public double? Price { get; set; }
        public double? Amount { get; set; }
        public double? Discount { get; set; }
        public string Unit { get; set; }
        public string Memo { get; set; }
        public double? SPrice { get; set; }
        public double? PPrice { get; set; }
        public string Spec { get; set; }
        public string TaxType { get; set; }
        public List<Out20List> out20List { get; set; }
        public List<Phase20List> phaseList { get; set; }
        public bool IsTrue { get; set; }
        public string ErrorMessage { get; set; }
        public string PriceType { get; set; }
    }
}
