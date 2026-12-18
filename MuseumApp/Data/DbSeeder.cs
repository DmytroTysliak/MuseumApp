using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MuseumApp.Models;

namespace MuseumApp.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(MuseumDbContext db)
    {
        if (await db.Exhibits.AnyAsync() || await db.Visitors.AnyAsync()) return;

        var today = DateOnly.FromDateTime(DateTime.Today);

        var curator = new Employee
        {
            Name = "Олена Коваль",
            Email = "curator@museum.local",
            Role = "Curator",
            Login = "curator"
        };
        // Лише для розробки. Пароль: Museum123!
        curator.PasswordHash = new PasswordHasher<Employee>().HashPassword(curator, "Museum123!");
        db.Employees.Add(curator);

        var visitor = new Visitor
        {
            Name = "Dmytro",
            Email = "dmytro@example.com",
            Phone = "+380991234567",
            RegistrationDate = new DateTime(2026, 10, 16, 0, 0, 0, DateTimeKind.Utc)
        };
        db.Visitors.Add(visitor);

        // 5 початкових експонатів з лабораторної №8 + по одній виставці на кожен
        Exhibition? first = null;
        int n = 0;

        void Add(string title, string author, int? year, DateOnly start, DateOnly end, string[] tags, string hall)
        {
            n++;
            var exhibit = new Exhibit
            {
                Name = title,
                Author = author,
                CreationYear = year,
                Description = "Експонат із колекції музею.",
                Condition = "Good",
                InventoryNumber = $"INV-{n:D4}",
                PhotoUrl = $"https://picsum.photos/seed/museum{n}/600/450",
                Tags = tags.ToList()
            };

            var exhibition = new Exhibition
            {
                Title = $"Виставка «{title}»",
                Description = $"Виставка експонату «{title}».",
                StartDate = start,
                EndDate = end,
                Capacity = 100,
                Status = ExhibitionStatus.For(start, end, today),
                Employee = curator,
                ExhibitLinks =
                {
                    new ExhibitionExhibit
                    {
                        Exhibit = exhibit,
                        Hall = hall,
                        DisplayOrder = 1,
                        StartDisplay = start,
                        EndDisplay = end
                    }
                }
            };

            db.Exhibitions.Add(exhibition);
            first ??= exhibition;
        }

        Add("Зоряна ніч", "Вінсент ван Гог", 1889, new(2026, 9, 1), new(2026, 11, 30), new[] { "живопис", "постімпресіонізм" }, "Зала 1");
        Add("Дівчина з перловою сережкою", "Ян Вермеєр", 1665, new(2026, 9, 15), new(2026, 12, 15), new[] { "портрет" }, "Зала 1");
        Add("Кобзар", "Тарас Шевченко", 1840, new(2026, 10, 1), new(2027, 1, 31), new[] { "рукопис", "поезія" }, "Зала 2");
        Add("Тіні на воді", "Олександр Мурашко", null, new(2026, 10, 20), new(2027, 1, 20), new[] { "живопис" }, "Зала 2");
        Add("Трипільська ваза", "Невідомий майстер", null, new(2026, 11, 5), new(2027, 2, 28), new[] { "кераміка", "археологія" }, "Зала 3");

        // Приклад бронювання
        db.Bookings.Add(new Booking
        {
            Visitor = visitor,
            Exhibition = first!,
            BookingDate = new DateTime(2026, 10, 16, 12, 30, 0, DateTimeKind.Utc),
            VisitDate = new DateOnly(2026, 10, 20),
            VisitTime = new TimeOnly(11, 0),
            Quantity = 2,
            Status = BookingStatus.Confirmed,
            TotalPrice = 300m
        });

        await db.SaveChangesAsync();
    }
}
