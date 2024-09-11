using ERP6.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.ViewModels.Stock20
{
    /// <summary>
    /// 產品促銷
    /// </summary>
    public class PromotionsVM
    {
        /// <summary>
        /// 調價單號列表
        /// </summary>
        public List<string> PromotionsNoList { get; set; }

        /// <summary>
        /// 促銷單資料
        /// </summary>
        public Models.Stock20 Promotion { get; set; }

        /// <summary>
        /// 客戶下拉選單
        /// </summary>
        public List<SelectListItem> CustomerList { get; set; }

        /// <summary>
        /// 促銷單明細
        /// </summary>
        public List<PromotionsDetail> PromotionsDetails { get; set; }
    }

    /// <summary>
    /// 產品促銷明細
    /// </summary>
    public class PromotionsDetail
    {
        /// <summary>
        /// 產品促銷明細資料
        /// </summary>
        public Stock11 PromotionsDetailData { get; set; }

        /// <summary>
        /// 產品下拉選單
        /// </summary>
        public List<SelectListItem> ProductList { get; set; }

        /// <summary>
        /// 稅別
        /// </summary>
        public List<SelectListItem> TaxTypeDropdown { get; set; }

        public PromotionsDetail()
        {
            TaxTypeDropdown = new List<SelectListItem>()
            {
                new SelectListItem{Text="免稅",Value="免稅"},
                new SelectListItem{Text="應稅",Value="應稅"}
            };
        }
    }
}