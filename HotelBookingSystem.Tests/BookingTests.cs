using Xunit;
using HotelBookingSystem.BLL.Services;
using HotelBookingSystem.DAL.Entities;
using HotelBookingSystem.BLL.Exceptions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace HotelBookingSystem.Tests
{
    public class BookingTests : IDisposable
    {
        //окремі файли для тестів
        private const string TestHotelsFile = "test_hotels.json";
        private const string TestBookingsFile = "test_bookings.json";
        
        private readonly BookingService _bookingService;
        private readonly HotelService _hotelService;

        public BookingTests()
        {
            //ARRANGE (Підготовка)
            
            File.WriteAllText(TestHotelsFile, "[]");
            File.WriteAllText(TestBookingsFile, "[]");

            //створення сервісів
            _hotelService = new HotelService(TestHotelsFile);
            _bookingService = new BookingService(TestBookingsFile, _hotelService);

            //тестовий готель з однією кімнатою
            _hotelService.AddHotel(new Hotel
            {
                Name = "Test Hotel",
                City = "Test City",
                Rooms = new List<Room> 
                { 
                    new Room { Number = 101, PricePerNight = 1000, Capacity = 2 } 
                }
            });
        }

        [Fact]
        public void CreateBooking_ValidData_ShouldCalculatePriceCorrectly()
        {
            // ARRANGE - організування
            int hotelId = 1;
            int room = 101;
            DateTime start = DateTime.Today;
            DateTime end = DateTime.Today.AddDays(3);

            // ACT - дія
            _bookingService.CreateBooking(hotelId, 1, room, start, end, "Test");

            // ASSERT - перевірка
            var bookings = _bookingService.GetBookingsByPeriod(start, end);
            Assert.Single(bookings);
            Assert.Equal(3000, bookings[0].TotalPrice); 
        }

        [Fact]
        public void CreateBooking_RoomBusy_ShouldThrowValidationException()
        {
            // ARRANGE
            // Створюємо першу бронь на 1-5 число
            _bookingService.CreateBooking(1, 1, 101, new DateTime(2025, 1, 1), new DateTime(2025, 1, 5), "First");

            // ACT & ASSERT
            // Пробуємо створити другу бронь на 3-7 число (перетин дат!)
            Assert.Throws<ValidationException>(() => 
            {
                _bookingService.CreateBooking(1, 2, 101, new DateTime(2025, 1, 3), new DateTime(2025, 1, 7), "Second");
            });
        }

        [Fact]
        public void CreateBooking_InvalidDates_ShouldThrowException()
        {
            //виїхати раніше, ніж заїхали
            Assert.Throws<ValidationException>(() => 
                _bookingService.CreateBooking(1, 1, 101, DateTime.Today.AddDays(5), DateTime.Today, "Fail"));
        }

        public void Dispose()
        {
            if (File.Exists(TestHotelsFile)) File.Delete(TestHotelsFile);
            if (File.Exists(TestBookingsFile)) File.Delete(TestBookingsFile);
        }
    }
}