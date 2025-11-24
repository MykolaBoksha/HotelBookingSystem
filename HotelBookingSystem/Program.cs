using HotelBookingSystem.BLL.Services;
using HotelBookingSystem.DAL.Entities;
using System;
using System.Text;

namespace HotelBookingSystem 
{
    class Program
    {
        //файли будуть створені в папці bin/Debug/netX.X/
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
                Console.WriteLine("=== СИСТЕМА БРОНЮВАННЯ ===");
                Console.WriteLine("1. Готелі");
                Console.WriteLine("2. Клієнти");
                Console.WriteLine("3. Бронювання");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                try
                {
                    switch (Console.ReadLine())
                    {
                        case "1": HotelMenu(); break;
                        case "2": ClientMenu(); break;
                        case "3": BookingMenu(); break;
                        case "0": return;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nПОМИЛКА: {ex.Message}");
                    Console.WriteLine("Натисніть будь-яку клавішу...");
                    Console.ReadKey();
                }
            }
        }

        static void HotelMenu()
        {
            Console.WriteLine("\n--- ГОТЕЛІ ---");
            Console.WriteLine("1. Додати");
            Console.WriteLine("2. Список");
            Console.WriteLine("3. Пошук");
            Console.Write("-> ");
            
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                Console.Write("Назва: "); string name = Console.ReadLine();
                Console.Write("Місто: "); string city = Console.ReadLine();
                var h = new Hotel { Name = name, City = city };
                
                Console.Write("Кількість кімнат: ");
                int count = int.Parse(Console.ReadLine());
                for(int i=0; i<count; i++)
                {
                    Console.Write($"Номер кімнати #{i+1}: ");
                    int num = int.Parse(Console.ReadLine());
                    Console.Write("Ціна: ");
                    decimal price = decimal.Parse(Console.ReadLine());
                    h.Rooms.Add(new Room { Number = num, PricePerNight = price, Capacity = 2 });
                }
                hotelService.AddHotel(h);
            }
            else if (choice == "2")
            {
                foreach(var h in hotelService.GetAll())
                    Console.WriteLine($"ID {h.Id}: {h.Name} ({h.City})");
                Console.ReadKey();
            }
            else if (choice == "3")
            {
                Console.Write("Пошук: ");
                foreach(var h in hotelService.Search(Console.ReadLine()))
                    Console.WriteLine($"Знайдено: {h.Name}");
                Console.ReadKey();
            }
        }

        static void ClientMenu()
        {
            Console.WriteLine("\n--- КЛІЄНТИ ---");
            Console.WriteLine("1. Додати");
            Console.WriteLine("2. Список");
            Console.Write("-> ");
            
            if (Console.ReadLine() == "1")
            {
                Console.Write("Ім'я: "); string fname = Console.ReadLine();
                Console.Write("Прізвище: "); string lname = Console.ReadLine();
                clientService.AddClient(new Client { FirstName = fname, LastName = lname });
            }
            else
            {
                foreach(var c in clientService.GetAll())
                    Console.WriteLine($"{c.Id}. {c.FirstName} {c.LastName}");
                Console.ReadKey();
            }
        }

        static void BookingMenu()
        {
            Console.WriteLine("\n--- БРОНЮВАННЯ ---");
            Console.WriteLine("1. Нова заявка");
            Console.WriteLine("2. Змінити текст заявки");
            Console.Write("-> ");

            if (Console.ReadLine() == "1")
            {
                Console.Write("ID Готелю: "); int hId = int.Parse(Console.ReadLine());
                Console.Write("ID Клієнта: "); int cId = int.Parse(Console.ReadLine());
                Console.Write("Номер кімнати: "); int rNum = int.Parse(Console.ReadLine());
                Console.Write("Дата заїзду (рік-місяць-день): "); DateTime start = DateTime.Parse(Console.ReadLine());
                Console.Write("Дата виїзду: "); DateTime end = DateTime.Parse(Console.ReadLine());
                Console.Write("Коментар: "); string txt = Console.ReadLine();

                bookingService.CreateBooking(hId, cId, rNum, start, end, txt);
                Console.WriteLine("Успішно!");
                Console.ReadKey();
            }
            else
            {
                Console.Write("ID Бронювання: "); int bId = int.Parse(Console.ReadLine());
                Console.Write("Новий текст: "); string txt = Console.ReadLine();
                bookingService.UpdateBookingText(bId, txt);
            }
        }
    }
}
