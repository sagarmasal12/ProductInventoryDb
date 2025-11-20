namespace PractInventory.Models
{
    public class MedicalProducts
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Manufacturer {  get; set; }
        public string BatchNumber {  get; set; }
        public DateTime ExpiryDate {  get; set; }
        public decimal PurchasePrice {  get; set; }
        public decimal SellingPrice {  get; set; }
        public int StockQuantity { get; set; }
    }
}
