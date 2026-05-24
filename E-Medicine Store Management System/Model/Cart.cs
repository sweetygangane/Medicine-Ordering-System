namespace Emedicine
{
    public class Cart
    {
        public int Id { get; set;}
        public int UserId { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }

        public int MedicineID { get; set; }
    }
}
