using ERP6.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.ViewModels.ChStock
{
    /// <summary>
    /// 盤點單
    /// </summary>
    public class InventoryVM
    {
        /// <summary>
        /// 盤點單號列表
        /// </summary>
        public List<string> InventoryNo { get; set; }

        /// <summary>
        /// 盤點單資料
        /// </summary>
        public Chstock10 Inventory { get; set; }
    }

    /// <summary>
    /// 盤點單明細
    /// </summary>
    public class InventoryDetail
    {
        /// <summary>
        /// 盤點單明細資料
        /// </summary>
        public Chstock11 InventoryDetailData { get; set; }

        /// <summary>
        /// 產品下拉選單
        /// </summary>
        public List<SelectListItem> ProductDropdown { get; set; }
    }
}
