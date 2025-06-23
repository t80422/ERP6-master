using System.Collections.Generic;

namespace ERP6.ViewModels.Bou
{
    public class IndexVM : FormVM
    {
        public List<ListItem> List { get; set; }
    }

    public class ListItem
    {
        public string QuNo;
        public string CusName;
    }
}
