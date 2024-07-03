using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.ViewModels.Out
{
    public class C208ExportViewModel
    {
        /// <summary>
        /// 出貨日期(起)
        /// </summary>
        public string BeginOutDate { get; set; }

        /// <summary>
        /// 出貨日期(迄)
        /// </summary>
        public string EndOutDate { get; set; }

        /// <summary>
        /// 客戶(起)
        /// </summary>
        public string BeginCoNo { get; set; }

        /// <summary>
        /// 客戶(迄)
        /// </summary>
        public string EndCoNo { get; set; }

        /// <summary>
        /// 業務人員(起)
        /// </summary>
        public string BeginPeNo { get; set; }

        /// <summary>
        /// 業務人員(迄)
        /// </summary>
        public string EndPeNo { get; set; }

        /// <summary>
        /// 司機(起)
        /// </summary>
        public string BeginDriveNo { get; set; }

        /// <summary>
        /// 司機(迄)
        /// </summary>
        public string EndDriveNo { get; set; }

        /// <summary>
        /// 帳款月份
        /// </summary>
        public string PayMonth { get; set; }

        /// <summary>
        /// 出貨類別
        /// </summary>
        public string OutType { get; set; }

        /// <summary>
        /// 稅別
        /// </summary>
        public string TaxType { get; set; }
        //public List<C208MainData> c208MainData { get; set; }

        /// <summary>
        /// 幣別
        /// </summary>
        public string Ntus { get; set; }

        /// <summary>
        /// 產品編號
        /// </summary>
        public string PartNo { get; set; }

        /// <summary>
        /// 報表顯示設定
        /// </summary>
        public string ShowType { get; set; }
        //public List<C208SecondaryData> c208SecondaryData { get; set; }
    }
    //public class C208MainData
    //{
    //    /// <summary>
    //    /// 出貨單號
    //    /// </summary>
    //    public string OutNo { get; set; }
    //}

    //public class C208SecondaryData
    //{
    //    /// <summary>
    //    /// 出貨單號
    //    /// </summary>
    //    public string OutNo { get; set; }

    //    /// <summary>
    //    /// 出貨日
    //    /// </summary>
    //    public string OutDate { get; set; }

    //    /// <summary>
    //    /// 客戶編號
    //    /// </summary>
    //    public string CoNo { get; set; }

    //    /// <summary>
    //    /// 客戶名稱
    //    /// </summary>
    //    public string CoName { get; set; }

    //    /// <summary>
    //    /// 類別
    //    /// </summary>
    //    public string ClassType { get; set; }

    //    /// <summary>
    //    /// 業務人員
    //    /// </summary>
    //    public string PeNo { get; set; }

    //    /// <summary>
    //    /// 產品編號
    //    /// </summary>
    //    public string PartNo { get; set; }

    //    /// <summary>
    //    /// 品名規格
    //    /// </summary>
    //    public string Spec { get; set; }

    //    /// <summary>
    //    /// 數量
    //    /// </summary>
    //    public double? Qty { get; set; }

    //    /// <summary>
    //    /// 單位
    //    /// </summary>
    //    public string Unit { get; set; }

    //    /// <summary>
    //    /// 單價
    //    /// </summary>
    //    public double? Price { get; set; }

    //    /// <summary>
    //    /// %
    //    /// </summary>
    //    public double? Discount { get; set; }

    //    /// <summary>
    //    /// 金額
    //    /// </summary>
    //    public double? Amount { get; set; }
    //}
}
