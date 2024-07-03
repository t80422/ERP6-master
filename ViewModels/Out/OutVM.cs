using ERP6.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace ERP6.ViewModels.Out
{
    public class OutVM
    {
        /// <summary>
        /// 列表用
        /// </summary>
        public IEnumerable<Out10> Out10List { get; set; }

        /// <summary>
        /// 出貨類型選單
        /// </summary>
        public List<SelectListItem> OutTypeList { get; set; }

        /// <summary>
        /// 結帳類型選單
        /// </summary>
        public List<SelectListItem> DlienList { get; set; }

        /// <summary>
        /// 搜尋用
        /// </summary>
        public Out10 Out10 { get; set; }

        /// <summary>
        /// 今日起始訂單
        /// </summary>
        public string TodayOrderId_Start { get; set; }

        /// <summary>
        /// 今日終止訂單
        /// </summary>
        public string TodayOrderId_End { get; set; }

        public OutVM()
        {
            OutTypeList = new List<SelectListItem>()
            {
                new SelectListItem{Text="出貨",Value="1"},
                new SelectListItem{Text="出貨退回",Value="2"}
            };

            DlienList = new List<SelectListItem>()
            {
                new SelectListItem{Text="15",Value="15"},
                new SelectListItem { Text = "20", Value = "20" },
                new SelectListItem { Text = "25", Value = "25" },
                new SelectListItem { Text = "月底", Value = "月底" },
                new SelectListItem { Text = "21", Value = "21" },
                new SelectListItem { Text = "31", Value = "31" }
            };
        }
    }
}