using HotelBookingSystem.BLL.Exceptions;
using HotelBookingSystem.DAL.Entities;
using HotelBookingSystem.DAL.Repositories;
using System.Collections.Generic;
using System.Linq;

namespace HotelBookingSystem.BLL.Services
{
    public class ClientService
    {
        private readonly JsonRepository<Client> _repository;

        public ClientService(string dbPath)
        {
            _repository = new JsonRepository<Client>(dbPath);
        }

        public void AddClient(Client client)
        {
            if (string.IsNullOrWhiteSpace(client.LastName))
                throw new ValidationException("Прізвище обов'язкове.");

            var clients = _repository.GetAll();
            client.Id = clients.Any() ? clients.Max(c => c.Id) + 1 : 1;
            clients.Add(client);
            _repository.SaveAll(clients);
        }

        public void DeleteClient(int id)
        {
            var clients = _repository.GetAll();
            var client = clients.FirstOrDefault(c => c.Id == id);
            if (client == null) throw new EntityNotFoundException("Клієнта не знайдено");
            clients.Remove(client);
            _repository.SaveAll(clients);
        }

        public void UpdateClient(Client updatedClient)
        {
            var clients = _repository.GetAll();
            var existing = clients.FirstOrDefault(c => c.Id == updatedClient.Id);
            if (existing == null) throw new EntityNotFoundException("Клієнта не знайдено");

            existing.FirstName = updatedClient.FirstName;
            existing.LastName = updatedClient.LastName;
            existing.PhoneNumber = updatedClient.PhoneNumber;
            _repository.SaveAll(clients);
        }

        public List<Client> GetAllSorted(string sortBy) // name або surname
        {
            var clients = _repository.GetAll();
            if (sortBy == "name")
                return clients.OrderBy(c => c.FirstName).ToList();
            if (sortBy == "surname")
                return clients.OrderBy(c => c.LastName).ToList();
            return clients;
        }

        public List<Client> GetAll() => _repository.GetAll();
    }
}