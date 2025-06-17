using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP6.ViewModels.Bou
{
    public class BouPrintVM
    {
        /// <summary>
        /// 當前頁數
        /// </summary>
        /// <value></value>
        public int CurrentPage { get; set; } = 1;

        /// <summary>
        /// 總頁數
        /// </summary>
        /// <value></value>
        public int TotalPages
        {
            get
            {
                if (Items == null || !Items.Any())
                    return 1;

                return (int)Math.Ceiling(Items.Count / (double)ItemsPerPage);
            }
        }

        /// <summary>
        /// 客戶名稱
        /// </summary>
        /// <value></value>
        public string CustomerName { get; set; }

        /// <summary>
        /// 聯絡人員
        /// </summary>
        /// <value></value>
        public string ContactPerson { get; set; }

        /// <summary>
        /// 報價單號
        /// </summary>
        /// <value></value>
        public string QuoteNumber { get; set; }

        /// <summary>
        /// 聯絡電話
        /// </summary>
        /// <value></value>
        public string Phone { get; set; }

        /// <summary>
        /// 傳真
        /// </summary>
        /// <value></value>
        public string Fax { get; set; }

        /// <summary>
        /// 報價日期
        /// </summary>
        /// <value></value>
        public DateTime QuoteDate { get; set; }

        /// <summary>
        /// 付款方式
        /// </summary>
        /// <value></value>
        public string PaymentMethod { get; set; }

        /// <summary>
        /// 生效日期
        /// </summary>
        /// <value></value>
        public DateTime EffectiveDate { get; set; }

        /// <summary>
        /// 送貨地址
        /// </summary>
        /// <value></value>
        public string DeliveryAddress { get; set; }

        public const int ItemsPerPage = 44;
        public List<BouPrintItemVM> Items { get; set; } = new List<BouPrintItemVM>();

        public List<BouPrintItemVM> GetCurrentPageItems()
        {
            if (Items == null || !Items.Any())
                return new List<BouPrintItemVM>();

            return Items.Skip((CurrentPage - 1) * ItemsPerPage).Take(ItemsPerPage).ToList();
        }

        /// <summary>
        /// 備註
        /// </summary>
        /// <value></value>
        public string Note { get; set; }

        /// <summary>
        /// 報價人
        /// </summary>
        /// <value></value>
        public string Quoter { get; set; }
    }

    public class BouPrintItemVM
    {
        public int No { get; set; }
        public string BarCode { get; set; }
        public string ProductName { get; set; }
        public double Quantity { get; set; }
        public string Unit { get; set; }
        public double UnitPrice { get; set; }
        public double ReferencePrice { get; set; }
        public double GrossProfitPercentage { get; set; }
        public string TaxType { get; set; }
        public string Remark { get; set; }
    }
}