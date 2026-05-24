namespace Emedicine.Model
{
    public class OrderItems
    {
        public int Id { get; set; }
        public int OrderID { get; set; }
        public int MedicineID { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
