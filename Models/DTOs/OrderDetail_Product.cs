namespace ERP6.Models.DTOs
{
    public class OrderDetail_Product
    {
        public string BarCode { get; set; }
        public string ProductName { get; set; }
        public double Quantity { get; set; }
        public string Unit { get; set; }
        public double UnitPrice { get; set; }
        public double Discount { get; set; }
        public double Amount { get; set; }
        public double? ReferencePrice { get; set; }
        public string Tax { get; set; }
        public string Memo { get; set; }
        public int Broken { get; set; }
        public int Expired { get; set; }
        public int Perfect { get; set; }
        public int Other { get; set; }
    }
}
