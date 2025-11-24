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

        public List<Client> GetAll() => _repository.GetAll();
    }
}