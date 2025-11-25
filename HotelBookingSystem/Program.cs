using HotelBookingSystem.BLL.Services;
using HotelBookingSystem.DAL.Entities;
using System;
using System.Text;

namespace HotelBookingSystem 
{
    class Program
    {
        //ініціалізація сервісів
        static HotelService hotelService = new HotelService("hotels.json");
        static ClientService clientService = new ClientService("clients.json");
        static BookingService bookingService = new BookingService("bookings.json", hotelService);

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== СИСТЕМА БРОНЮВАННЯ ГОТЕЛЮ (Варіант 3) ===");
                Console.WriteLine("1. Управління готелями");
                Console.WriteLine("2. Управління клієнтами");
                Console.WriteLine("3. Бронювання та Заявки");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                try
                {
                    string choice = Console.ReadLine() ?? "";
                    switch (choice)
                    {
                        case "1": HotelMenu(); break;
                        case "2": ClientMenu(); break;
                        case "3": BookingMenu(); break;
                        case "0": return;
                        default: break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[!] ПОМИЛКА: {ex.Message}");
                    Console.WriteLine("Натисніть будь-яку клавішу...");
                    Console.ReadKey();
                }
            }
        }

        // --- МЕНЮ ГОТЕЛІВ ---
        static void HotelMenu()
        {
            Console.Clear();
            Console.WriteLine("--- ГОТЕЛІ ---");
            Console.WriteLine("1. Додати готель");
            Console.WriteLine("2. Список всіх готелів");
            Console.WriteLine("3. Пошук готелю");
            Console.WriteLine("4. Видалити готель");
            Console.WriteLine("0. Назад");
            Console.Write("-> ");
            
            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                Console.Write("Назва: "); string name = Console.ReadLine() ?? "";
                Console.Write("Місто: "); string city = Console.ReadLine() ?? "";
                Console.Write("Опис: "); string desc = Console.ReadLine() ?? "";
                
                var h = new Hotel { Name = name, City = city, Description = desc };
                
                Console.Write("Кількість кімнат для створення: ");
                int count = int.Parse(Console.ReadLine() ?? "0");
                
                for(int i=0; i<count; i++)
                {
                    Console.WriteLine($"Кімната #{i+1}:");
                    Console.Write("  Номер (напр. 101): "); int num = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("  Ціна за ніч: "); decimal price = decimal.Parse(Console.ReadLine() ?? "0");
                    Console.Write("  Місць: "); int cap = int.Parse(Console.ReadLine() ?? "0");
                    h.Rooms.Add(new Room { Number = num, PricePerNight = price, Capacity = cap });
                }
                hotelService.AddHotel(h);
                Console.WriteLine("Готель успішно додано!");
                Console.ReadKey();
            }
            else if (choice == "2")
            {
                foreach(var h in hotelService.GetAll())
                {
                    Console.WriteLine($"ID: {h.Id} | {h.Name} ({h.City}) | Кімнат: {h.Rooms.Count}");
                    Console.WriteLine($"   Опис: {h.Description}");
                }
                Console.ReadKey();
            }
            else if (choice == "3")
            {
                Console.Write("Введіть назву або місто: ");
                string keyword = Console.ReadLine() ?? "";
                var results = hotelService.Search(keyword);
                foreach(var h in results)
                    Console.WriteLine($"Знайдено: ID {h.Id} - {h.Name}");
                Console.ReadKey();
            }
            else if (choice == "4")
            {
                Console.Write("Введіть ID готелю для видалення: ");
                int id = int.Parse(Console.ReadLine() ?? "0");
                hotelService.DeleteHotel(id);
                Console.WriteLine("Видалено.");
                Console.ReadKey();
            }
        }

        // --- МЕНЮ КЛІЄНТІВ ---
        static void ClientMenu()
        {
            Console.Clear();
            Console.WriteLine("--- КЛІЄНТИ ---");
            Console.WriteLine("1. Додати клієнта");
            Console.WriteLine("2. Список всіх клієнтів");
            Console.WriteLine("3. Список (сортувати по Імені)");    // Вимога 2.6
            Console.WriteLine("4. Список (сортувати по Прізвищу)"); // Вимога 2.7
            Console.WriteLine("5. Видалити клієнта");               // Вимога 2.2
            Console.WriteLine("0. Назад");
            Console.Write("-> ");
            
            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                Console.Write("Ім'я: "); string fname = Console.ReadLine() ?? "";
                Console.Write("Прізвище: "); string lname = Console.ReadLine() ?? "";
                Console.Write("Телефон: "); string phone = Console.ReadLine() ?? "";
                clientService.AddClient(new Client { FirstName = fname, LastName = lname, PhoneNumber = phone });
                Console.WriteLine("Клієнта додано.");
                Console.ReadKey();
            }
            else if (choice == "2") DisplayClients(clientService.GetAll());
            else if (choice == "3") DisplayClients(clientService.GetAllSorted("name"));
            else if (choice == "4") DisplayClients(clientService.GetAllSorted("surname"));
            else if (choice == "5")
            {
                Console.Write("Введіть ID клієнта для видалення: ");
                int id = int.Parse(Console.ReadLine() ?? "0");
                clientService.DeleteClient(id); 
                Console.WriteLine("Клієнта видалено.");
                Console.ReadKey();
            }
        }

        static void DisplayClients(System.Collections.Generic.List<Client> list)
        {
            Console.WriteLine("\nСписок клієнтів:");
            foreach (var c in list)
            {
                Console.WriteLine($"ID: {c.Id} | {c.FirstName} {c.LastName} | Тел: {c.PhoneNumber}");
            }
            Console.ReadKey();
        }

        // --- МЕНЮ БРОНЮВАННЯ ---
        static void BookingMenu()
        {
            Console.Clear();
            Console.WriteLine("--- БРОНЮВАННЯ ---");
            Console.WriteLine("1. Створити заявку (Забронювати)"); // Вимога 1.5, 3.1
            Console.WriteLine("2. Переглянути вільні номери");      // Вимога 3.5
            Console.WriteLine("3. Змінити текст заявки");           // Вимога 1.7
            Console.WriteLine("4. Скасувати бронювання");           // Вимога 1.6, 3.2
            Console.WriteLine("5. Переглянути заявки за період");   // Вимога 1.8
            Console.WriteLine("0. Назад");
            Console.Write("-> ");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                //підказка ID готелів
                Console.WriteLine("\nДоступні готелі:");
                foreach(var h in hotelService.GetAll()) Console.WriteLine($"ID: {h.Id} - {h.Name}");
                
                Console.Write("\nВведіть ID Готелю: "); 
                int hId = int.Parse(Console.ReadLine() ?? "0");
                
                Console.Write("Введіть ID Клієнта: "); 
                int cId = int.Parse(Console.ReadLine() ?? "0");
                
                Console.Write("Номер кімнати: "); 
                int rNum = int.Parse(Console.ReadLine() ?? "0");
                
                Console.Write("Дата заїзду (yyyy-mm-dd): "); 
                DateTime start = DateTime.Parse(Console.ReadLine() ?? DateTime.Now.ToString());
                
                Console.Write("Дата виїзду (yyyy-mm-dd): "); 
                DateTime end = DateTime.Parse(Console.ReadLine() ?? DateTime.Now.AddDays(1).ToString());
                
                Console.Write("Текст заявки / Побажання: "); 
                string text = Console.ReadLine() ?? "";

                bookingService.CreateBooking(hId, cId, rNum, start, end, text);
                Console.WriteLine("Успішно заброньовано!");
                Console.ReadKey();
            }
            else if (choice == "2")
            {
                Console.Write("ID Готелю: "); int hId = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Дата початку: "); DateTime s = DateTime.Parse(Console.ReadLine() ?? DateTime.Now.ToString());
                Console.Write("Дата кінця: "); DateTime e = DateTime.Parse(Console.ReadLine() ?? DateTime.Now.ToString());
                
                var freeRooms = bookingService.GetFreeRooms(hId, s, e);
                Console.WriteLine("\nВільні номери:");
                foreach(var r in freeRooms)
                    Console.WriteLine($"Кімната {r.Number} (Місць: {r.Capacity}) - {r.PricePerNight} грн");
                Console.ReadKey();
            }
            else if (choice == "3")
            {
                Console.Write("ID Бронювання: "); int bId = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Новий текст заявки: "); string txt = Console.ReadLine() ?? "";
                bookingService.UpdateBookingText(bId, txt);
                Console.WriteLine("Оновлено.");
                Console.ReadKey();
            }
            else if (choice == "4")
            {
                Console.Write("ID Бронювання для скасування: "); 
                int bId = int.Parse(Console.ReadLine() ?? "0");
                
                bookingService.CancelBooking(bId);
                Console.WriteLine("Бронювання скасовано.");
                Console.ReadKey();
            }
            else if (choice == "5")
            {
                Console.Write("Початок періоду: "); DateTime s = DateTime.Parse(Console.ReadLine() ?? DateTime.Now.ToString());
                Console.Write("Кінець періоду: "); DateTime e = DateTime.Parse(Console.ReadLine() ?? DateTime.Now.ToString());
                
                
                var list = bookingService.GetBookingsByPeriod(s, e);
                foreach(var b in list)
                {
                    Console.WriteLine($"Бронь #{b.Id}: Готель {b.HotelId}, Кімната {b.RoomNumber}, Сума {b.TotalPrice}");
                }
                Console.ReadKey();
            }
        }
    }
}