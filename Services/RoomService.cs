using FinalProject.Models;

namespace FinalProject.Services
{
    public class RoomService
    {
        // Використовуємо екземпляр списку, який створюється лише один раз
        private readonly List<StudioRoom> _rooms = new()
        {
            new StudioRoom { Id = 1, Name = "Зала 'Light & Loft'", Description = "Простора зала з величезними вікнами, цегляними стінами та фактурними меблями. Ідеально для портретів.", PricePerHour = 600 },
            new StudioRoom { Id = 2, Name = "Зала 'Neon Future'", Description = "Темна локація з великою кількістю керованих неонових вивісок, гнучкого неону та кіберпанк атмосферою.", PricePerHour = 750 },
            new StudioRoom { Id = 3, Name = "Зала 'Royal Classic'", Description = "Класичний інтер'єр з каміном, ліпниною, витонченою люстрою та розкішним диваном.", PricePerHour = 800 }
        };

        public List<StudioRoom> GetActiveRooms()
        {
            // .ToList() створює НОВУ копію списку для кожної сторінки, 
            // що унеможливлює склеювання та дублювання даних в пам'яті
            return _rooms.Where(r => r.IsActive).ToList();
        }

        public StudioRoom? GetRoomById(int id)
        {
            return _rooms.FirstOrDefault(r => r.Id == id);
        }
    }
}