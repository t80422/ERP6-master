using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace ERP6.Models
{
    public partial class Stock20
    {
        /// <summary>
        /// 調價單號
        /// </summary>
        public string SpNo { get; set; }
        /// <summary>
        /// 有效日期(起)
        /// </summary>
        public string Bdate { get; set; }
        /// <summary>
        /// 有效日期(迄)
        /// </summary>
        public string Edate { get; set; }
        /// <summary>
        /// 客戶編號
        /// </summary>
        public string CoNo { get; set; }
        /// <summary>
        /// 備註
        /// </summary>
        public string Memo { get; set; }
        /// <summary>
        /// 輸入人員
        /// </summary>
        public string Userid { get; set; }
    }
}
