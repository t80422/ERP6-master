using ERP6.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.ViewModels.Customer
{
    public class CustomerVM : CommonSelectLists
    {
        public Cstm10 Cstm10 { get; set; }

        public List<CusListItem> CusList { get; set; }

        /// <summary>
        /// 業務選單
        /// </summary>
        public SelectList SalesList { get; set; }

        /// <summary>
        /// 司機選單
        /// </summary>
        public SelectList DriverList { get; set; }

        /// <summary>
        /// 區域選單
        /// </summary>
        public SelectList AreaList { get; set; }

        /// <summary>
        /// 售價類別選單
        /// </summary>
        public SelectList PriceTypeList { get; set; }

        public bool IsAddOrEditMode { get; set; }
    }

    public class CusListItem
    {
        public string CoNo { get; set; }
        public string CoName { get; set; }
    }
}
