namespace Ekinox.API.Models
{
    public class Product
    {
        // Primary Key (Benzersiz Kimlik)
        public int Id { get; set; }

        // Ürün Adı
        public string Title { get; set; } = string.Empty;

        // Fiyat (Küsüratlı olabileceği için decimal)
        public decimal Price { get; set; }

        // Eski Fiyat (İndirimsiz hal - Nullable yani boş olabilir)
        public decimal? OldPrice { get; set; }

        // Kategori
        public string Category { get; set; } = string.Empty;

        // Yeni mi? (True/False)
        public bool IsNew { get; set; }

        // Çok Satan mı? (True/False)
        public bool Bestseller { get; set; }

        // Tanıtım Videosu Linki (Boş olabilir)
        public string? VideoUrl { get; set; }

        // Resim Yolları (Veritabanında virgülle ayrılmış string olarak tutacağız, sonra listeye çevireceğiz)
        // Şimdilik sadece tek bir ana resim tutalım, işleri karmaşıklaştırmayalım.
        public string ImageUrl { get; set; } = string.Empty;
    }
}