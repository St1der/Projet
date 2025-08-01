using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Projet
{
    public class Statik
    {
        public static class Logger
        {
            public static void LogInfo(string message) =>
                Console.WriteLine($"[INFO] {DateTime.Now}: {message}");

            public static void LogError(string message) =>
                Console.WriteLine($"[ERROR] {DateTime.Now}: {message}");
        }

   
        public static class Validator
        {
            public static bool IsValidEmail(string email) =>
                email.Contains("@") && email.Contains(".");

            public static bool IsStrongPassword(string password) =>
                password.Length >= 8 &&
                password.Any(char.IsDigit) &&
                password.Any(char.IsUpper);
        }

        
        public static class AppSettings
        {
            public const int MaxBorrowDays = 30;
            public const int MaxBooksPerUser = 5;
            public const string DataDirectory = "LibraryData";
        }

       
        public struct Address
        {
            public string City { get; set; }
            public string Street { get; set; }
            public string ZipCode { get; set; }

            public override string ToString() => $"{Street}, {City}, {ZipCode}";
        }

        
        public class Result<T>
        {
            public bool IsSuccess { get; }
            public T Value { get; }
            public string Error { get; }

            private Result(bool success, T value, string error)
            {
                IsSuccess = success;
                Value = value;
                Error = error;
            }

            public static Result<T> Success(T value) => new(true, value, null);
            public static Result<T> Failure(string error) => new(false, default, error);
        }

       
        public struct Pair<T1, T2>
        {
            public T1 First { get; }
            public T2 Second { get; }

            public Pair(T1 first, T2 second)
            {
                First = first;
                Second = second;
            }

            public override string ToString() => $"({First}, {Second})";
        }

        
        public static class StringFormatter
        {
            public static string CapitalizeWords(string input) =>
                string.Join(" ", input.Split(' ')
                    .Where(w => !string.IsNullOrWhiteSpace(w))
                    .Select(word => char.ToUpper(word[0]) + word.Substring(1).ToLower()));

            public static string TrimLongText(string text, int maxLength) =>
                text.Length > maxLength ? text.Substring(0, maxLength) + "..." : text;
        }

        
        public static class ArrayHelper
        {
            public static List<T> FindDuplicates<T>(IEnumerable<T> items)
            {
                return items.GroupBy(i => i)
                            .Where(g => g.Count() > 1)
                            .Select(g => g.Key)
                            .ToList();
            }
        }

        
        public static class JsonStorage
        {
            public static void SaveToFile<T>(List<T> data, string fileName)
            {
                Directory.CreateDirectory(AppSettings.DataDirectory);
                string path = Path.Combine(AppSettings.DataDirectory, fileName);
                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, json);
            }

            public static List<T> LoadFromFile<T>(string fileName)
            {
                string path = Path.Combine(AppSettings.DataDirectory, fileName);
                if (!File.Exists(path)) return new List<T>();
                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<List<T>>(json);
            }
        }

        
        public class ResourceDisposer : IDisposable
        {
            private bool disposed = false;

            public void Dispose()
            {
                if (!disposed)
                {
                    disposed = true;
                    GC.SuppressFinalize(this);
                }
            }
        }

    }
}
