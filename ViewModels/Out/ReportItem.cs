namespace ERP6.ViewModels.Out
{
    public class ReportItem
    {
        public string PartNo { get; set; }
        public string ProductName { get; set; }
        public double Quantity { get; set; }
        public string Unit { get; set; }
        public double Price { get; set; }
        public double Discount { get; set; }
        public double Amount { get; set; }
        public string Note { get; set; }
        public double TotalAmount { get; set; }
        public double ReferencePrice { get; set; }
        public double Tax { get; set; }
    }
}
