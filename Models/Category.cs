namespace Ekinox.API.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        
        // Ana sayfadaki o efsanevi resimli kartlar için
        public string ImageUrl { get; set; } = string.Empty; 
    }
}