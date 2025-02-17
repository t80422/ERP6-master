using ERP6.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace ERP6.ViewModels.In
{
    public class InVM : CommonSelectLists
    {
        public In10 In10 { get; set; }
        public List<string> In10List { get; set; }
        public SelectList MemoList { get; set; }
        public List<InDetail> InDetails { get; set; }
    }

    public class InDetail
    {
        /// <summary>
        /// 序號
        /// </summary>
        public string Serno { get; set; }

        /// <summary>
        /// 採購單號
        /// </summary>
        public string InNo { get; set; }

        /// <summary>
        /// 產品編號
        /// </summary>
        public string ProductNo { get; set; }

        /// <summary>
        /// 產品名稱
        /// </summary>
        public string ProdcutName { get; set; }

        /// <summary>
        /// 數量
        /// </summary>
        public double Qty { get; set; }

        /// <summary>
        /// 單位
        /// </summary>
        public string Unit { get; set; }

        /// <summary>
        /// 稅別
        /// </summary>
        public string TaxType { get; set; }

        /// <summary>
        /// 單價
        /// </summary>
        public double UnitPrice { get; set; }

        /// <summary>
        /// 折扣率
        /// </summary>
        public double Discount { get; set; }

        /// <summary>
        /// 金額
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 有效日期
        /// </summary>
        public DateTime? ExpiryDate {  get; set; }

        /// <summary>
        /// 備註
        /// </summary>
        public string Memo { get; set; }
    }
}
