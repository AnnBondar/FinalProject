using FinalProject.Models;
using System.Collections.Generic;
using System.Linq;

namespace FinalProject.Services
{
    public class BookingService
    {
        private readonly AppDbContext _context;

        // Впроваджуємо контекст бази даних через конструктор
        public BookingService(AppDbContext context)
        {
            _context = context;
        }

        // Зберігаємо замовлення в реальну таблицю БД
        public void AddBooking(Booking booking)
        {
            _context.Bookings.Add(booking);
            _context.SaveChanges(); // Фіксуємо зміни у файлі studio.db
        }

        // Забираємо замовлення з бази даних
        public List<Booking> GetAllBookings()
        {
            return _context.Bookings.OrderByDescending(b => b.CreatedAt).ToList();
        }
    }
}