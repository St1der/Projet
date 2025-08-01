using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Projet.Domain;
using static Projet.Statik;

namespace Projet
{
    public class Bonus
    {

        public class PaymentProcessor
        {
            public void ProcessPayment(User user, double amount)
            {
                try
                {
                    if (amount <= 0)
                        throw new ArgumentException("Amount must be positive");

                    Console.WriteLine($"Payment:{amount:C} processed:{user.Name}");
                }
                catch (Exception ex)
                {
                    Logger.LogError($"failed:{ex.Message}");
                }
            }
        }

        public abstract class DiscountCalculator
        {
            public abstract double ApplyDiscount(double originalPrice);
        }

        public class StudentDiscount : DiscountCalculator
        {
            public override double ApplyDiscount(double originalPrice) => originalPrice * 0.8;
        }

        public class LoyaltyDiscount : DiscountCalculator
        {
            public override double ApplyDiscount(double originalPrice) => originalPrice * 0.9;
        }

        public static class EventLogger
        {
            private static readonly string logFile = "eventlog.json";
            private static List<string> logs = new();

            public static void LogEvent(string message)
            {
                logs.Add($"{DateTime.Now}: {message}");
                File.WriteAllText(logFile, System.Text.Json.JsonSerializer.Serialize(logs));
            }
        }


        public class LoginSession
        {
            public string Token { get; private set; }
            public DateTime ExpiresAt { get; private set; }

            public LoginSession()
            {
                Renew();
            }

            public void Renew()
            {
                Token = Guid.NewGuid().ToString();
                ExpiresAt = DateTime.Now.AddMinutes(30);
            }

            public bool IsExpired() => DateTime.Now > ExpiresAt;
        }


        public class Admin : User
        {
            public List<int> BannedUserIds { get; set; } = new List<int>();

            public void BanUserAccount(int userId)
            {
                if (!BannedUserIds.Contains(userId))
                {
                    BannedUserIds.Add(userId);
                    Console.WriteLine($"UserID: {userId}.");
                }
                else
                {
                    Console.WriteLine($"UserID: {userId}banned.");
                }
            }
        }

        public static class LibraryClock
        {
            public static DateTime Now { get; private set; } = DateTime.Now;

            public static void AdvanceDays(int days)
            {
                Now = Now.AddDays(days);
                Console.WriteLine($"Simulated: {Now.ToShortDateString()}");
            }
        }


        public class BookPreviewService
        {
            public void CutText(string summary, int maxLength)
            {
                if (summary.Length > maxLength)
                    Console.WriteLine(summary.Substring(0, maxLength) + "...");
                else
                    Console.WriteLine(summary);
            }
        }

        public static class EmailTemplateGenerator
        {
            public static string GenerateWelcomeEmail(User user)
            {
                return $"Salam {user.Name}.";
            }

            internal static object GenerateWelcomeEmail(string user)
            {
                throw new NotImplementedException();
            }
        }


        public static class BackupManager
        {
            public static void Backup<T>(List<T> data, string fileName)
            {
                try
                {
                    string json = System.Text.Json.JsonSerializer.Serialize(data, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(fileName, json);
                    Console.WriteLine("successfully");
                }
                catch (Exception ex)
                {
                    Logger.LogError("failed:" + ex.Message);
                }
            }

            public static List<T> Restore<T>(string fileName)
            {
                try
                {
                    if (!File.Exists(fileName))
                        throw new FileNotFoundException("not found");

                    string json = File.ReadAllText(fileName);
                    return System.Text.Json.JsonSerializer.Deserialize<List<T>>(json);
                }
                catch (Exception ex)
                {
                    Logger.LogError("Restore failed: " + ex.Message);
                    return new List<T>();
                }
            }

            internal static void Backup(List<Book> books, List<User> users)
            {
                throw new NotImplementedException();
            }
        }


        public static class ErrorHandler
        {
            public static void Handle(Action action)
            {
                try
                {
                    action.Invoke();
                }
                catch (Exception ex)
                {
                    Logger.LogError("Ex:" + ex.Message);
                }
            }
        }
    }
}
