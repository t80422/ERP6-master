using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace ERP6.ViewModels
{
    public class CommonSelectLists
    {
        /// <summary>
        /// 售價類別選單
        /// </summary>
        public List<SelectListItem> InPriceTypeList { get; set; }

        /// <summary>
        /// 銀行選單
        /// </summary>
        public List<SelectListItem> BankList { get; set; }

        /// <summary>
        /// 結帳日選單
        /// </summary>
        public List<SelectListItem> DlienList { get; set; }

        /// <summary>
        /// 稅別選單
        /// </summary>
        public List<SelectListItem> TaxTypeList { get; set; }

        /// <summary>
        /// 客戶類別選單
        /// </summary>
        public List<SelectListItem> CusTypeList { get; set; }

        /// <summary>
        /// 單價列印選單
        /// </summary>
        public List<SelectListItem> PrintPriceList { get; set; }

        /// <summary>
        /// 幣別選單
        /// </summary>
        public List<SelectListItem> NtusList { get; set; }

        public SelectList Accno10List { get; set; }

        /// <summary>
        /// 進貨類別選單
        /// </summary>
        public List<SelectListItem> PurchaseCategoryList { get; set; }

        /// <summary>
        /// 出貨類型
        /// </summary>
        public List<SelectListItem> OrderType {  get; set; }

        public CommonSelectLists()
        {
            InPriceTypeList = new List<SelectListItem>()
            {
                new SelectListItem{Text="進價一",Value="進價一"},
                new SelectListItem{Text="進價二",Value="進價二"},
                new SelectListItem{Text="進價三",Value="進價三"},
            };

            BankList = new List<SelectListItem>()
            {
                new SelectListItem{Text="臺灣銀行",Value="臺灣銀行"},
                new SelectListItem{Text="上海銀行",Value="上海銀行"},
                new SelectListItem{Text="板信銀行",Value="板信銀行"},
                new SelectListItem{Text="淡水信合社",Value="淡水信合社"},
                new SelectListItem{Text="中華郵政",Value="中華郵政"},
                new SelectListItem{Text="聯邦銀行",Value="聯邦銀行"},
                new SelectListItem{Text="遠東銀行",Value="遠東銀行"},
                new SelectListItem{Text="元大銀行",Value="元大銀行"},
                new SelectListItem{Text="玉山銀行",Value="玉山銀行"},
                new SelectListItem{Text="萬泰銀行",Value="萬泰銀行"},
                new SelectListItem{Text="華南銀行",Value="華南銀行"},
                new SelectListItem{Text="台新銀行",Value="台新銀行"},
                new SelectListItem{Text="大眾銀行",Value="大眾銀行"},
                new SelectListItem{Text="日盛銀行",Value="日盛銀行"},
                new SelectListItem{Text="安泰銀行",Value="安泰銀行"},
                new SelectListItem{Text="中國信託商業銀行",Value="中國信託商業銀行"},
                new SelectListItem{Text="永豐銀行",Value="永豐銀行"},
                new SelectListItem{Text="第一銀行",Value="第一銀行"},
                new SelectListItem{Text="合作金庫",Value="合作金庫"},
                new SelectListItem{Text="台灣中小銀行",Value="台灣中小銀行"},
                new SelectListItem{Text="台北富邦商業銀行",Value="台北富邦商業銀行"},
                new SelectListItem{Text="國泰世華商業銀行",Value="國泰世華商業銀行"},
                new SelectListItem{Text="土地銀行",Value="土地銀行"},
                new SelectListItem{Text="彰化銀行",Value="彰化銀行"},
                new SelectListItem{Text="兆豐商銀",Value="兆豐商銀"},
                new SelectListItem{Text="花旗(台灣)銀行",Value="花旗(台灣)銀行"},
                new SelectListItem{Text="渣打國際商銀",Value="渣打國際商銀"},
                new SelectListItem{Text="台中商銀",Value="台中商銀"},
                new SelectListItem{Text="京城商銀",Value="京城商銀"},
                new SelectListItem{Text="匯豐(台灣)銀行",Value="匯豐(台灣)銀行"},
                new SelectListItem{Text="大台北銀行",Value="大台北銀行"},
                new SelectListItem{Text="華泰商業銀行",Value="華泰商業銀行"},
                new SelectListItem{Text="台灣新光商銀",Value="台灣新光商銀"},
                new SelectListItem{Text="台北五信",Value="台北五信"},
                new SelectListItem{Text="台北九信",Value="台北九信"},
                new SelectListItem{Text="陽信銀行",Value="陽信銀行"},
                new SelectListItem{Text="基隆一信",Value="基隆一信"},
                new SelectListItem{Text="基隆二信",Value="基隆二信"},
                new SelectListItem{Text="淡水一信",Value="淡水一信"},
                new SelectListItem{Text="桃園農會",Value="桃園農會"},
                new SelectListItem{Text="大溪農會",Value="大溪農會"},
                new SelectListItem{Text="楊梅農會",Value="楊梅農會"},
                new SelectListItem{Text="大園農會",Value="大園農會"},
                new SelectListItem{Text="樹林農會",Value="樹林農會"},
                new SelectListItem{Text="鶯歌農會",Value="鶯歌農會"},
                new SelectListItem{Text="三峽農會",Value="三峽農會"},
                new SelectListItem{Text="八里農會",Value="八里農會"},
                new SelectListItem{Text="農會",Value="農會"},
                new SelectListItem{Text="信用合作社",Value="信用合作社"},
                new SelectListItem{Text="漁會",Value="漁會"},
            };

            DlienList = new List<SelectListItem>()
            {
                new SelectListItem{Text="15",Value="15"},
                new SelectListItem{Text="20",Value="20"},
                new SelectListItem{Text="25",Value="25"},
                new SelectListItem{Text="月底",Value="月底"},
                new SelectListItem{Text="21",Value="21"},
                new SelectListItem{Text="31",Value="31"},
            };

            TaxTypeList = new List<SelectListItem>()
            {
                new SelectListItem{Text="零稅",Value="0"},
                new SelectListItem{Text="外加",Value="1"},
                new SelectListItem{Text="內含",Value="2"},
            };

            CusTypeList = new List<SelectListItem>()
            {
                new SelectListItem{Text="銷付",Value="1"},
                new SelectListItem{Text="進付",Value="2"},
            };

            PrintPriceList = new List<SelectListItem>()
            {
                new SelectListItem{Text="是",Value="Y"},
                new SelectListItem{Text="否",Value="N"},
            };

            NtusList = new List<SelectListItem>()
            {
                new SelectListItem{Text="NTD",Value="NTD"},
            };

            PurchaseCategoryList = new List<SelectListItem>()
            {
                new SelectListItem {Text="進貨", Value="1" },
                new SelectListItem {Text="進貨退出", Value="2" },
                new SelectListItem {Text="樣品", Value="3" },
                new SelectListItem {Text="寄庫進貨", Value="4" },
            };

            OrderType = new List<SelectListItem>()
            {
                new SelectListItem{Text="出貨",Value="1"},
                new SelectListItem{Text="出貨退回",Value="2"}
            };
        }
    }
}
