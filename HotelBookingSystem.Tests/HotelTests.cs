using Xunit;
using HotelBookingSystem.BLL.Services;
using HotelBookingSystem.DAL.Entities;
using System;
using System.IO;
using System.Linq;

namespace HotelBookingSystem.Tests
{
    public class HotelTests : IDisposable
    {
        private const string TestFile = "test_hotels_service.json";
        private readonly HotelService _service;

        public HotelTests()
        {
            File.WriteAllText(TestFile, "[]");
            _service = new HotelService(TestFile);
        }

        [Fact]
        public void AddHotel_ShouldIncreaseCount()
        {
            // ACT
            _service.AddHotel(new Hotel { Name = "Hotel A", City = "Kyiv" });
            _service.AddHotel(new Hotel { Name = "Hotel B", City = "Lviv" });

            // ASSERT
            Assert.Equal(2, _service.GetAll().Count);
        }

        [Fact]
        public void Search_ShouldFindByName_IgnoreCase()
        {
            // ARRANGE
            _service.AddHotel(new Hotel { Name = "Grand Hotel", City = "Kyiv" });

            // ACT
            var result = _service.Search("grand"); 

            // ASSERT
            Assert.Single(result);
            Assert.Equal("Grand Hotel", result[0].Name);
        }

        public void Dispose()
        {
            if (File.Exists(TestFile)) File.Delete(TestFile);
        }
    }
}