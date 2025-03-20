using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace ERP6.ViewModels.Out
{
    public class IndexViewModel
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
        public List<Out10List> Out10List { get; set; }
        public List<Out20List> out20List { get; set; }
        public bool IsSearch { get; set; }
        public string Dlien { get; set; }
        public string Editid { get; set; }
        public string Tallyid { get; set; }
        public string TodayOrderId_Start { get; set; }
        public string TodayOrderId_End { get; set; }
        public string TodayReturnNum_Start { get; set; }
        public string TodayReturnNum_End { get; set; }

        /// <summary>
        /// 結帳日期選單
        /// </summary>
        public List<SelectListItem> DlienList { get; set; }

        public SelectList SalesList { get; set; }

        public IndexViewModel()
        {
            DlienList = new List<SelectListItem>()
            {
                new SelectListItem{Text="15",Value="15"},
                new SelectListItem { Text = "20", Value = "20" },
                new SelectListItem { Text = "25", Value = "25" },
                new SelectListItem { Text = "月底", Value = "月底" },
                new SelectListItem { Text = "21", Value = "21" },
                new SelectListItem { Text = "31", Value = "31" }
            };
        }
    }

    public class Out10List
    {
        public string OutNo { get; set; }
        public string Area { get; set; }
        public string OutType { get; set; }
        public string OutDate { get; set; }
        public string Paymonth { get; set; }
        public string Ntus { get; set; }
        public string CoNo { get; set; }
        public string CoName { get; set; }
        public string Memo { get; set; }
        public double? Total1 { get; set; }
        public string Userid { get; set; }
        public string StockPass { get; set; }
        public string YnClose { get; set; }
        public string PeNo { get; set; }
        public string KeyinDate { get; set; }
        public double? YesGet { get; set; }
        public double? CashDis { get; set; }
        /// <summary>
        /// 折讓金額
        /// </summary>
        public double? SubTot { get; set; }
        public double? NotGet { get; set; }
        public double? Total0 { get; set; }
        public double? Total { get; set; }
        public string DriveNo { get; set; }
        public double? Discount { get; set; }
        public double? Tax { get; set; }
        public double? Kg { get; set; }
        public string Promotion_No { get; set; }
        public int? Area_Order { get; set; }
        public string Dlien { get; set; }
    }

    public class Out20List
    {
        public string OutNo { get; set; }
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
        public double? STQty { get; set; }
        public bool IsSale { get; set; }
        public bool IsState { get; set; }
        public double? Kg { get; set; }
        public int? Bqty { get; set; }
        public int? Eqty { get; set; }
        public int? Pqty { get; set; }
        public int? Oqty { get; set; }
    }
}