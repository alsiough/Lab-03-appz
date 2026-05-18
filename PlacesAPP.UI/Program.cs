using System;
using PlacesApp.BLL.Services;
using PlacesApp.DAL.Entities;
using PlacesApp.DAL.Interfaces;
using PlacesApp.DAL.Repositories;

namespace PlacesApp.UI
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            using IUnitOfWork uow = new UnitOfWork();
            SeedData(uow);

            PlaceService placeService = new PlaceService(uow);

            Console.WriteLine("=== Система Відгуків про Місця (Foursquare/Google Places) ===");

            var places = placeService.GetAllPlaces();
            Console.WriteLine("\nДоступні місця:");
            foreach (var p in places)
            {
                Console.WriteLine($"[{p.Id}] {p.Name} - {p.Address}");
            }

            int currentUserId = 1;
            int managerId = 2;  
            int selectedPlaceId = 1; 

            Console.WriteLine("\n[Дія] Користувач залишає відгук із фотографією...");
            placeService.LeaveReview(currentUserId, selectedPlaceId, "Чудове місце для проведення масштабних івентів, багато простору.", "C:/photos/expo_2025.jpg");
            Console.WriteLine("Відгук успішно збережено!");

            Console.WriteLine("\n[Дія] Спроба звичайного користувача додати запитання...");
            try
            {
                placeService.AddQuestionToPlace(currentUserId, selectedPlaceId, "Чи є знижки на паркування?");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Відхилено]: {ex.Message}");
            }

            Console.WriteLine("\n[Дія] Менеджер додає запитання...");
            placeService.AddQuestionToPlace(managerId, selectedPlaceId, "Чи є в залі місце для виступу хору або жива музика?");
            Console.WriteLine("Запитання додано успішно!");

            Console.WriteLine("\n[Дія] Користувачі відповідають на запитання закладу:");
            var questions = placeService.GetQuestionsForPlace(selectedPlaceId);
            foreach (var q in questions)
            {
                Console.WriteLine($"Питання від закладу: {q.Text}");
                placeService.AnswerQuestion(currentUserId, q.Id, "Так, акустика чудова, є сцена.");
                Console.WriteLine("Вашу відповідь записано.");
            }

            Console.WriteLine("\nДемонстрація завершена. Натисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void SeedData(IUnitOfWork uow)
        {
            uow.Users.Add(new UserEntity { Name = "Олександр (Користувач)", Role = UserRole.RegularUser });
            uow.Users.Add(new UserEntity { Name = "Адміністратор (Менеджер)", Role = UserRole.Manager });

            uow.Places.Add(new PlaceEntity { Name = "Pochayna Event Hall", Address = "Київ, просп. Степана Бандери, 23" });
            uow.Places.Add(new PlaceEntity { Name = "Корпус НАУ", Address = "Київ, просп. Любомира Гузара, 1" });

            uow.Save();
        }
    }
}