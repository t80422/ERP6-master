using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace ERP6.Models
{
    public partial class Pur10
    {
        /// <summary>
        /// 採購單號
        /// </summary>
        public string PurNo { get; set; }
        /// <summary>
        /// 採購日期
        /// </summary>
        public string PurDate { get; set; }
        /// <summary>
        /// 交貨日期
        /// </summary>
        public string SendDate { get; set; }
        /// <summary>
        /// 廠商編號
        /// </summary>
        public string VendorNo { get; set; }
        /// <summary>
        /// 幣別
        /// </summary>
        public string Ntus { get; set; }
        /// <summary>
        /// 採購人員
        /// </summary>
        public string PeNo { get; set; }
        /// <summary>
        /// 金額總計
        /// </summary>
        public double? Total { get; set; }
        /// <summary>
        /// 備註
        /// </summary>
        public string Memo { get; set; }
        public string YnPur { get; set; }
        /// <summary>
        /// 異動人員
        /// </summary>
        public string Userid { get; set; }
        /// <summary>
        /// 表尾
        /// </summary>
        public string PaperTail { get; set; }
        /// <summary>
        /// 應稅合計
        /// </summary>
        public double? Total1 { get; set; }
        /// <summary>
        /// 免稅合計
        /// </summary>
        public double? Total0 { get; set; }
        /// <summary>
        /// 進貨單號
        /// </summary>
        public string InNo { get; set; }
    }
}
