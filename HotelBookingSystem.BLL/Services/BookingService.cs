using HotelBookingSystem.BLL.Exceptions;
using HotelBookingSystem.DAL.Entities;
using HotelBookingSystem.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelBookingSystem.BLL.Services
{
    public class BookingService
    {
        private readonly JsonRepository<Booking> _bookingRepo;
        private readonly HotelService _hotelService;

        public BookingService(string bookingDb, HotelService hotelService)
        {
            _bookingRepo = new JsonRepository<Booking>(bookingDb);
            _hotelService = hotelService;
        }

        public void CreateBooking(int hotelId, int clientId, int roomNumber, DateTime start, DateTime end, string text)
        {
            if (start >= end) throw new ValidationException("Дата виїзду має бути пізніше дати заїзду.");

            var hotel = _hotelService.GetById(hotelId);
            var room = hotel.Rooms.FirstOrDefault(r => r.Number == roomNumber);

            if (room == null) throw new EntityNotFoundException("Номер не існує в цьому готелі.");

            var allBookings = _bookingRepo.GetAll();
            //перевірка зайнятості
            bool isBusy = allBookings.Any(b =>
                b.HotelId == hotelId &&
                b.RoomNumber == roomNumber &&
                (start < b.EndDate && end > b.StartDate));

            if (isBusy) throw new ValidationException("Цей номер вже зайнятий на вибрані дати.");

            var booking = new Booking
            {
                Id = allBookings.Any() ? allBookings.Max(b => b.Id) + 1 : 1,
                HotelId = hotelId,
                ClientId = clientId,
                RoomNumber = roomNumber,
                StartDate = start,
                EndDate = end,
                RequestText = text,
                TotalPrice = (end - start).Days * room.PricePerNight
            };

            allBookings.Add(booking);
            _bookingRepo.SaveAll(allBookings);
        }

        public List<Room> GetFreeRooms(int hotelId, DateTime start, DateTime end)
        {
            var hotel = _hotelService.GetById(hotelId);
            var bookings = _bookingRepo.GetAll()
                .Where(b => b.HotelId == hotelId && (start < b.EndDate && end > b.StartDate))
                .ToList();

            var busyNumbers = bookings.Select(b => b.RoomNumber).Distinct();
            return hotel.Rooms.Where(r => !busyNumbers.Contains(r.Number)).ToList();
        }

        public void UpdateBookingText(int bookingId, string newText)
        {
            var bookings = _bookingRepo.GetAll();
            var booking = bookings.FirstOrDefault(b => b.Id == bookingId);
            if (booking == null) throw new EntityNotFoundException("Замовлення не знайдено.");

            booking.RequestText = newText;
            _bookingRepo.SaveAll(bookings);
        }

        public void CancelBooking(int bookingId)
        {
            var bookings = _bookingRepo.GetAll();
            var booking = bookings.FirstOrDefault(b => b.Id == bookingId);
            if (booking == null) throw new EntityNotFoundException("Бронювання не знайдено");
            bookings.Remove(booking);
            _bookingRepo.SaveAll(bookings);
        }

        public List<Booking> GetBookingsByPeriod(DateTime start, DateTime end)
        {
            return _bookingRepo.GetAll()
                .Where(b => b.StartDate >= start && b.EndDate <= end)
                .ToList();
        }
    }
}