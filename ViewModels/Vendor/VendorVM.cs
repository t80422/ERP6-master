using ERP6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.ViewModels.Vendor
{
    public class VendorVM : CommonSelectLists
    {
        public Vendor10 Vendor10 { get; set; }
        public List<VendorListItem> VendorList { get; set; }

    }

    public class VendorListItem
    {
        public string VendorNo { get; set; }
        public string Name { get; set; }
    }
}
