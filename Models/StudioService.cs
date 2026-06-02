namespace FinalProject.Models
{
    public class StudioService
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsSelected { get; set; } // Прапорець: вибрав користувач цю послугу чи ні
    }
}