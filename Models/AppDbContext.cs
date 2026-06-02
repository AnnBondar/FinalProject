using Microsoft.EntityFrameworkCore;

namespace FinalProject.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Наша таблиця замовлень у базі даних
        public DbSet<Booking> Bookings { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Оскільки SQLite не вміє напряму зберігати списки рядків (List<string>),
            // ми вчимо його конвертувати обрані послуги у звичайний рядок через кому і назад
            modelBuilder.Entity<Booking>()
                .Property(b => b.SelectedServices)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                );
        }
    }
}