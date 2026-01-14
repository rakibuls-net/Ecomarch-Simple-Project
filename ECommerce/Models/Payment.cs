namespace ECommerce.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public string PaymentMethod { get; set; }
        public string TransactionId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Status { get; set; }

        // Foreign Key
        public int OrderId { get; set; }

        // Navigation Property
        public virtual Order Order { get; set; }
    }
}
