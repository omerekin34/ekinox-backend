namespace Ekinox.API.Models
{
    public class Order
    {
        public int Id { get; set; }
        
        // Müşteriye vereceğimiz havalı sipariş takip numarası (Örn: EKX-8472)
        public string OrderCode { get; set; } = string.Empty;
        
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerAddress { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        
        // Siparişin durumu (Yeni eklendiğinde otomatik "Sipariş Alındı" olacak)
        public string Status { get; set; } = "Sipariş Alındı"; 
        
        public DateTime OrderDate { get; set; } = DateTime.Now;
    }
}