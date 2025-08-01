using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Projet.Domain;

namespace Projet
{
    internal class AiLike
    {

        public class RecommendationEngine
        {
            public List<Book> GetRecommendations(User user, List<Book> allBooks)
            {

                var borrowed = user.borrow?.Select(x => x.book).ToList() ?? new List<Book>();
                var recommended = new List<Book>();

                foreach (var book in allBooks)
                {
                    if (!borrowed.Contains(book))
                    {
                        double score = SimilarityCalculator.CalculateSimilarity(book, borrowed);
                        if (score >= 0.5)
                        {
                            recommended.Add(book);
                        }



                    }
                }
                return recommended
                    .OrderBy(x => x.Title.ToString())
                    .Take(5)
                    .ToList();
            }

            internal IEnumerable<Book?> GetRecommendations(string user, List<Book> books)
            {
                throw new NotImplementedException();
            }
        }


        public static class SimilarityCalculator
        {
            public static double CalculateSimilarity(Book book, List<Book> userBooks)
            {
                if (userBooks == null || userBooks.Count == 0) return 0;

                double similaritySum = 0;


                foreach (var b in userBooks)
                {
                    if (b.Author.ToString() == book.Author.ToString())
                        similaritySum += 0.5;
                    if (b.Title.ToString() == book.Title.ToString())
                        similaritySum += 0.3;
                }

                return similaritySum / userBooks.Count;
            }
        }

        public class TagAnalyzer
        {
            public List<string> AnalyzeTags(Book book)
            {
                var tags = new List<string>();
                if (book.Title.ToString().ToLower().Contains("ai")) tags.Add("Technology");
                if (book.Title.ToString().ToLower().Contains("love")) tags.Add("Romance");
                return tags;
            }
        }


        public class AIAttribute : Attribute
        {
            public string Description { get; set; }

            public AIAttribute(string description = "AI Class")
            {
                Description = description;
            }
        }

        public static class JsonDateOnlyConverter
        {
            public static string ConvertToString(DateOnly date) =>
                date.ToString("yyyy-MM-dd");

            public static DateOnly ConvertFromString(string value) =>
                DateOnly.Parse(value);
        }

        public static class UsageStatistics
        {
            public static User GetMostActiveUser(List<User> users)
            {
                return users.OrderByDescending(u => u.borrow?.Count ?? 0).FirstOrDefault();
            }

            public static List<Book> GetMostBorrowedBooks(List<User> users, int count = 5)
            {
                var allBorrowedBooks = users
                    .SelectMany(u => u.borrow ?? new List<BorrowRecord>())
                    .Select(br => br.book)
                    .GroupBy(b => b.Title.ToString())
                    .Select(g => new { BookTitle = g.Key, Count = g.Count(), FirstBook = g.First() })
                    .OrderByDescending(g => g.Count)
                    .Take(count)
                    .Select(g => g.FirstBook)
                    .ToList();

                return allBorrowedBooks;
            }
        }

        public class BookComparer : IComparer<Book>
        {
            public enum SortMode { Title /*, Author */ }

            private readonly SortMode mode;

            public BookComparer(SortMode mode)
            {
                this.mode = mode;
            }
            public int Compare(Book x, Book y)
            {
                return mode switch
                {
                    SortMode.Title => x.Title.ToString().CompareTo(y.Title.ToString()),
                    _ => 0
                };
            }
        }
        public class FeedbackCollector
        {
            private List<string> feedbackList = new();


            public void Collect(string feedback)
            {
                feedbackList.Add(feedback);
            }

            public string Summarize()
            {
                return $"Collected:{feedbackList.Count}, \t Feedback:{feedbackList.FirstOrDefault()}";
            }
        }

        public class PasswordResetService
        {
            private Dictionary<string, string> resetTokens = new();

            public string RequestReset(string email)
            {
                string token = Guid.NewGuid().ToString();
                resetTokens[email] = token;
                return token;
            }

            
            public bool ValidateToken(string email, string token)
            {
                return resetTokens.ContainsKey(email) && resetTokens[email] == token;
            }
        }


        public class SessionManager
        {
            private Dictionary<string, DateTime> sessions = new();

            public void StartSession(string userId)
            {
                sessions[userId] = DateTime.Now;
            }

            public void EndSession(string userId)
            {
                sessions.Remove(userId);
            }

            public bool IsActive(string userId)
            {
                return sessions.ContainsKey(userId);
            }
        }
    }
}
