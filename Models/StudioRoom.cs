namespace FinalProject.Models
{
    public class StudioRoom
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal PricePerHour { get; set; }
        public string ImageUrl { get; set; } = "https://images.unsplash.com/photo-1603048588665-791ca8aea617?w=500"; // Тимчасова картинка з інтернету
        public bool IsActive { get; set; } = true;
    }
}