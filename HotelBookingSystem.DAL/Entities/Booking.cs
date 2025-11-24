using System;

namespace HotelBookingSystem.DAL.Entities
{
    public class Booking
    {
        public int Id { get; set; }
        public int HotelId { get; set; }
        public int ClientId { get; set; }
        public int RoomNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string RequestText { get; set; }
        public decimal TotalPrice { get; set; }
    }
}