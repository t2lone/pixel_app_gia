namespace PixelApp.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductArticle { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int ManufacturerId { get; set; }
        public string ManufacturerName { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public decimal DiscountPercent { get; set; }
        public string PhotoPath { get; set; }

        public decimal FinalPrice
        {
            get { return Price - (Price * DiscountPercent / 100m); }
        }

        public bool HasDiscount
        {
            get { return DiscountPercent > 0; }
        }
    }
}
