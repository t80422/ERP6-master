namespace ERP6.Models.DTOs
{
    public class Bou20ListDTO
    {
        public int Serno { get; set; }
        public string PartNo { get; set; }
        public string Spec { get; set; }
        public double Qty { get; set; }
        public string Unit { get; set; }
        public string TaxType { get; set; }
        public double Price { get; set; }
        public double Discount { get; set; }
        public double Amount { get; set; }
        public double SPrice { get; set; }
        public double Profit { get; set; }
        public string Memo { get; set; }

        /// <summary>
        /// 客戶牌價
        /// </summary>
        /// <value></value>
        public decimal PPrice { get; set; }
    }
}
