using ERP6.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace ERP6.ViewModels.Pur
{
    /// <summary>
    /// 採購單
    /// </summary>
    public class PurVM
    {
        /// <summary>
        /// 採購單號列表
        /// </summary>
        public List<string> PurNoList { get; set; }

        /// <summary>
        /// 採購單資料
        /// </summary>
        public Pur10 Purchase { get; set; }

        /// <summary>
        /// 廠商編號下拉選單
        /// </summary>
        public List<SelectListItem> VenderDropdown { get; set; }

        /// <summary>
        /// 採購人員下拉選單
        /// </summary>
        public List<SelectListItem> EmployeeDropdown { get; set; }

        /// <summary>
        /// 表尾下拉選單
        /// </summary>
        public List<SelectListItem> TableTailDropdown { get; set; }

        /// <summary>
        /// 明細資料
        /// </summary>
        public List<PurchaseDetail> PurchaseDetails { get; set; }
        
        public PurVM()
        {
            TableTailDropdown = new List<SelectListItem>()
            {
                new SelectListItem{Text="C204-1",Value="C204-1"},
                new SelectListItem{Text="C204-2",Value="C204-2"}
            };
        }
    }

    /// <summary>
    /// 採購明細
    /// </summary>
    public class PurchaseDetail
    {
        /// <summary>
        /// 採購明細資料
        /// </summary>
        public Pur20 PurDetailData { get; set; }

        /// <summary>
        /// 商品下拉選單
        /// </summary>
        public List<SelectListItem> ProductDropdown { get; set; }

        /// <summary>
        /// 稅別
        /// </summary>
        public List<SelectListItem> TaxTypeDropdown { get; set; }

        public PurchaseDetail()
        {
            TaxTypeDropdown = new List<SelectListItem>()
            {
                new SelectListItem{Text="免稅",Value="免稅"},
                new SelectListItem{Text="應稅",Value="應稅"}
            };
        }

    }
}
