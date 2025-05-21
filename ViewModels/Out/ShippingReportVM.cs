using NPOI.HSSF.Record.PivotTable;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP6.ViewModels.Out
{
    public class ShippingReportVM
    {
        // 出貨單資訊
        public string OrderNo { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public string CustomerPhone { get; set; }
        public string TaxId { get; set; }
        public string CustomerFax { get; set; }
        public string OrderDate { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages
        {
            get
            {
                if (Items == null || !Items.Any())
                    return 1;

                return (int)Math.Ceiling(Items.Count / (double)ItemsPerPage);
            }
        }
        public string DeliverySequence { get; set; }

        /// <summary>
        /// 地區
        /// </summary>
        public string Region { get; set; }
        public List<ShippingReportItemViewModel> Items { get; set; } = new List<ShippingReportItemViewModel>();

        // 底部資訊
        public string Remarks { get; set; }
        public string ShippedBy { get; set; }

        /// <summary>
        /// 理貨員
        /// </summary>
        public string TallyClerk { get; set; }

        /// <summary>
        /// 打單人員
        /// </summary>
        public string OrderPersonnel { get; set; }

        public double TotalAmount { get; set; }

        // 分頁
        public const int ItemsPerPage = 15;

        public List<ShippingReportItemViewModel> GetCurrentPageItems()
        {
            if(Items == null || !Items.Any())
                return new List<ShippingReportItemViewModel>();

            return Items.Skip((CurrentPage - 1) * ItemsPerPage).Take(ItemsPerPage).ToList();
        }

        /// <summary>
        /// 取得當前頁面小計
        /// </summary>
        /// <returns></returns>
        public double GetCurrentPageSubtotal()
        {
            return GetCurrentPageItems().Sum(x=>x.Amount);
        }

        public string ReportType { get; set; }
    }

    public class ShippingReportItemViewModel
    {
        public string ProductCode { get; set; }        // 貨品代號
        public string ProductName { get; set; }        // 產品名稱
        public double Quantity { get; set; }          // 數量
        public string Unit { get; set; }               // 單位
        public double UnitPrice { get; set; }         // 單價
        public double Discount { get; set; }           // 折扣
        public double Amount { get; set; }            // 金額
        public double? ReferencePrice { get; set; }   // 參考售價
        public string Tax { get; set; }                // 稅
        public string Remarks { get; set; }            // 備註

        // 退貨相關數量欄位 - 用於退回單
        public double? BrokenQty { get; set; }        // 破包退回數量
        public double? ExpiredQty { get; set; }       // 過期退回數量
        public double? GoodQty { get; set; }          // 良品入庫數量
        public double? DealerQty { get; set; }        // 經銷退回數量
    }
}
