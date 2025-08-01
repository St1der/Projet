using Projet;
using System.Text;
using static Projet.AiLike;
using static Projet.Bonus;
using static Projet.Domain;
using static Projet.Interface;
using static Projet.Statik;
public class Program
{
    
    private static void Main(string[] args)
    {

        
        var library = new Library
        {
            Books = new List<Book>(),
            Users = new List<User>()
        };

        var user = "ELvin";

        var book = new Book
        {
            Id = 1,
            Title = new StringBuilder("Yüz ilin tənhalığı"),
            Author = new StringBuilder("Gabriel García Márquez")
        };
        library.AddBook(book);

        Console.WriteLine("\n📚 Rəqəmsal Kitabxanaya Xoş Gəldiniz!");
        Console.WriteLine("=====================================");

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("\n1. Kitab əlavə et");
            Console.WriteLine("2. Kitabları göstər");
            Console.WriteLine("3. Xoş gəlmisiniz emaili göstər");
            Console.WriteLine("4. Tövsiyələri göstər (AI)");
            Console.WriteLine("5. Çıxış");
            Console.Write("Seçiminiz: ");
            var choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Kitabın adı: ");
                var title = Console.ReadLine();
                Console.Write("Müəllif: ");
                var author = Console.ReadLine();

                var newBook = new Book
                {
                    Id = library.Books.Count + 1,
                    Title = new StringBuilder(title),
                    Author = new StringBuilder(author)
                };
                library.AddBook(newBook);
            }
            else if (choice == "2")
            {
                Console.WriteLine("\n📖 Kitablar:");
                foreach (var b in library.Books)
                {
                    Console.WriteLine($"ID: {b.Id}, Adı: {b.Title}, Müəllif: {b.Author}");
                }
            }
            else if (choice == "3")
            {
                var email = EmailTemplateGenerator.GenerateWelcomeEmail(user);
                Console.WriteLine($"\n📧 Email:\n{email}");
            }
            else if (choice == "4")
            {
                var engine = new RecommendationEngine();
                var recommended = engine.GetRecommendations(user, library.Books);
                Console.WriteLine("\n🤖 Tövsiyə olunan kitablar:");
                foreach (var rec in recommended)
                {
                    Console.WriteLine($"- {rec.Title}");
                }
            }
            else if (choice == "5")
            {
                exit = true;
                Console.WriteLine("📌 Proqramdan çıxılır...");
            }
            else
            {
                Console.WriteLine("❌ Yanlış seçim. Zəhmət olmasa, düzgün nömrə daxil edin.");
            }
        }

       
     ;
    }
}