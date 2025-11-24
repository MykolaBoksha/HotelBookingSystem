using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;

namespace HotelBookingSystem.DAL.Repositories
{
    public class JsonRepository<T> where T : class
    {
        private readonly string _filePath;

        public JsonRepository(string fileName)
        {
            _filePath = fileName;
            //якщо файлу немає - створюємо пустий масив JSON
            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }

        public List<T> GetAll()
        {
            var json = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<T>>(json) ?? new List<T>();
        }

        public void SaveAll(List<T> items)
        {
            var json = JsonConvert.SerializeObject(items, Formatting.Indented);
            File.WriteAllText(_filePath, json);
        }
    }
}