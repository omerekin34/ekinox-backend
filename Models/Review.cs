namespace Ekinox.API.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty; // Maskelenmiş isim buraya gelecek
        public int Rating { get; set; }
        public string Text { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public bool IsApproved { get; set; } = true; // Admin panelinden gizlemek istersen diye
        public string ImageUrl { get; set; } = string.Empty;
    }
}