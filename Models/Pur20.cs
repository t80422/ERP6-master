using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace ERP6.Models
{
    public partial class Pur20
    {
        /// <summary>
        /// 採購單號
        /// </summary>
        public string PurNo { get; set; }
        /// <summary>
        /// 序號
        /// </summary>
        public int Serno { get; set; }
        /// <summary>
        /// 商品編號
        /// </summary>
        public string PartNo { get; set; }
        /// <summary>
        /// 採購量
        /// </summary>
        public double? Qty { get; set; }
        /// <summary>
        /// 單價
        /// </summary>
        public double? Price { get; set; }
        /// <summary>
        /// 金額
        /// </summary>
        public double? Amount { get; set; }
        /// <summary>
        /// 備註
        /// </summary>
        public string Memo { get; set; }
        /// <summary>
        /// 已進量
        /// </summary>
        public double? InQty { get; set; }
        /// <summary>
        /// 折扣率
        /// </summary>
        public double? Discount { get; set; }
        /// <summary>
        /// 單位
        /// </summary>
        public string Unit { get; set; }
    }
}
