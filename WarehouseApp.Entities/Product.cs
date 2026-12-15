namespace WarehouseApp.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Name { get; set; }
        public string Barcode { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string DisplayText => $"{Name} [{Barcode}] - Stok: {StockQuantity} eded";
    }
}