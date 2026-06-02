using System;
using System.Collections.Generic;

namespace FinalProject.Models // Якщо у вас назва Advanced_TODO_list, змініть тут і далі!
{
    public class Booking
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
        public int HoursCount { get; set; }
        public decimal TotalPrice { get; set; }
        public List<string> SelectedServices { get; set; } = new();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}