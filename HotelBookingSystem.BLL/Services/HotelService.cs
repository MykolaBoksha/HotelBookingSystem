using HotelBookingSystem.BLL.Exceptions;
using HotelBookingSystem.DAL.Entities;
using HotelBookingSystem.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelBookingSystem.BLL.Services
{
    public class HotelService
    {
        private readonly JsonRepository<Hotel> _repository;

        public HotelService(string dbPath)
        {
            _repository = new JsonRepository<Hotel>(dbPath);
        }

        public void AddHotel(Hotel hotel)
        {
            if (string.IsNullOrWhiteSpace(hotel.Name))
                throw new ValidationException("Назва готелю не може бути порожньою.");

            var hotels = _repository.GetAll();
            hotel.Id = hotels.Any() ? hotels.Max(h => h.Id) + 1 : 1;
            hotels.Add(hotel);
            _repository.SaveAll(hotels);
        }

        public void DeleteHotel(int id)
        {
            var hotels = _repository.GetAll();
            var hotel = hotels.FirstOrDefault(h => h.Id == id);
            if (hotel == null) throw new EntityNotFoundException("Готель не знайдено.");
            
            hotels.Remove(hotel);
            _repository.SaveAll(hotels);
        }

        public List<Hotel> GetAll() => _repository.GetAll();

        public Hotel GetById(int id)
        {
            return _repository.GetAll().FirstOrDefault(h => h.Id == id) 
                   ?? throw new EntityNotFoundException("Готель не знайдено.");
        }

        public List<Hotel> Search(string keyword)
        {
            return _repository.GetAll()
                .Where(h => h.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) || 
                            h.City.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}