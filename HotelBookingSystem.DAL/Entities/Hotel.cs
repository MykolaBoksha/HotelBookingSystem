using System.Collections.Generic;

namespace HotelBookingSystem.DAL.Entities
{
    public class Hotel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string City { get; set; }
        public List<Room> Rooms { get; set; } = new List<Room>();
    }

    public class Room
    {
        public int Number { get; set; }
        public decimal PricePerNight { get; set; }
        public int Capacity { get; set; }
    }
}