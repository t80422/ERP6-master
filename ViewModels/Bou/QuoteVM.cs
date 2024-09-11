using ERP6.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.ViewModels.Bou
{
    /// <summary>
    /// 報價單
    /// </summary>
    public class QuoteVM
    {
        /// <summary>
        /// 調價單號列表
        /// </summary>
        public List<string> QuoteNoList { get; set; }

        /// <summary>
        /// 報價單資料
        /// </summary>
        public Bou10 Quote { get; set; }

        /// <summary>
        /// 客戶下拉選單
        /// </summary>
        public List<SelectListItem> CustomerDropdown { get; set; }

        /// <summary>
        /// 付款方式下拉選單
        /// </summary>
        public List<SelectListItem> PayTypeDropdown { get; set; }

        /// <summary>
        /// 業務代號下拉選單
        /// </summary>
        public List<SelectListItem> SalesDropdown { get; set; }
    }

    /// <summary>
    /// 報價單明細
    /// </summary>
    public class QuoteDetail
    {
        /// <summary>
        /// 報價單明細資料
        /// </summary>
        public Bou20 QuoteDetailData { get; set; }

        /// <summary>
        /// 產品下拉選單
        /// </summary>
        public List<SelectListItem> ProductDropdown { get; set; }

        /// <summary>
        /// 單位下拉選單
        /// </summary>
        public List<SelectListItem> UnitDropdown { get; set; }

        /// <summary>
        /// 稅別下拉選單
        /// </summary>
        public List<SelectListItem> PayTypeDropdown { get; set; }

        public QuoteDetail()
        {
            PayTypeDropdown = new List<SelectListItem>()
            {
                new SelectListItem{Text="應稅",Value="應稅"},
                new SelectListItem{Text="免稅",Value="免稅"}
            };
        }

    }
}
