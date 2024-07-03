using System.Collections.Generic;
using X.PagedList;

namespace ERP6.ViewModels.Out
{
    public class AddViewModel
    {
        public string OutNo { get; set; }
        public string OutType { get; set; }
        public string OutDate { get; set; }
        public string Paymonth { get; set; }
        public string Ntus { get; set; }
        public string CoNo { get; set; }
        public string Memo { get; set; }
        public double? Total1 { get; set; }
        public string Userid { get; set; }
        public string StockPass { get; set; }
        public string YnClose { get; set; }
        public string PeNo { get; set; }
        public string KeyinDate { get; set; }
        public double? YesGet { get; set; }
        public double? CashDis { get; set; }
        public double? SubTot { get; set; }
        public double? NotGet { get; set; }
        public double? Total0 { get; set; }
        public double? Total { get; set; }
        public string DriveNo { get; set; }
        public double? Discount { get; set; }
        public double? Tax { get; set; }
        public double? Kg { get; set; }
        public string Promotion_No { get; set; }
        public List<Out10List> out10List { get; set; }
        public List<Out20List> out20List { get; set; }
        public List<Phase20List> phaseList { get; set; }
        public bool IsTrue { get; set; }
        public string ErrorMessage { get; set; }

        public string Dlien { get; set; }
        public string Editid { get; set; }
    }
    public class Phase20List
    {
        public string WhereUser { get; set; }

        public string Phase { get; set; }

        public string SerNo { get; set; }
    }
}
