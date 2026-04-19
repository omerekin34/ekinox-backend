namespace Ekinox.API.Models
{
    public class Favorite
    {
        public int Id { get; set; }
        public string UserEmail { get; set; } = string.Empty; // Kimin favorisi?
        public int ProductId { get; set; } // Hangi ürün?
    }
}