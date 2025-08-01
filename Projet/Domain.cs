using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet
{
     public class Domain
    {
        public class Book
        {
            public int Id { get; set; }
            public StringBuilder Title { get; set; }
            public StringBuilder Author { get; set; }

            void GetSummary()
            {
                Console.WriteLine($"Title: {Title}, Author: {Author}");
            }
            void ToString()
            {
                Console.WriteLine($"{Author}");
            }

        }
        public class User
        {
            internal readonly int Id;

            public StringBuilder  Name { get; set; }
            public MenberShip Membership { get; set; }
            public List<BorrowRecord> borrow { get; set; }
            public int id { get; internal set; }

            public void ViewBorrowedBooks()
            {

                Console.WriteLine($"Name:{Name} borrowed books:");
                foreach (var record in borrow)
                {
                    Console.WriteLine($"Borrow Date: {record.BorrowDate}, Due Date: {record.DueDate}");
                }
            }

        }
        public class MenberShip
        {
            public int Id { get; set; }
            public int DuramtionInMonhs { get; set; }
            public double Price { get; set; }
        }
        public class BorrowRecord
        {
            public Book book { get; set; }
            public DateOnly BorrowDate { get; set; }
            public DateOnly DueDate { get; set; }
            public void ReturnBook()
            {
                Console.WriteLine($"Book '{book.Title}' Take {BorrowDate} ' returned on {DueDate}");
            }
        }
        public class Review
        {
            public int Id { get; set; }
            public double Rating { get; set; }
            public StringBuilder Comment { get; set; }
            
            public void ToStarsString()
            {
                Console.WriteLine($"Rating:{Rating}");
                Console.WriteLine($"Comment:{Comment}");
            }
        }
        public class Author 
        {
            public StringBuilder Name { get; set; }
            public void GetBiography()
            {
                Console.WriteLine($"Author: {Name}");
            }
        }
        public class Genre
        {
            public StringBuilder Name { get; set; }
            public void GetPopularBooks()
            {
                Console.WriteLine($"Genre: {Name}");
            }
        }
        public class librarian
        {
            public int EmployeeId { get; set; }
            public void ApproveMembership()
            {
                Console.WriteLine($"Membership approved for user with ID: {EmployeeId}");
            }
        }
        public class Admin
        {
            public User inheritsUser { get; set; }
            public int BanUser { get; set; }
            public void BanUserAccount()
            {
                Console.WriteLine($"User with ID: {BanUser} has been banned.");
            }
        }

        public class Library
        {
            public List<Book> Books { get; set; }
            public List<User> Users { get; set; }

            public void AddBook(Book book)
            {
                if (Books == null)
                {
                    Books = new List<Book>();
                }
                Books.Add(book);
                Console.WriteLine($"Book '{book.Title}' added to the library.");
            }
            public void ReoveBook(Book book)
            {
                if (Books != null && Books.Contains(book))
                {
                    Books.Remove(book);
                    Console.WriteLine($"Book '{book.Title}' removed from the library.");
                }
                else
                {
                    Console.WriteLine($"Book '{book.Title}' not found in the library.");
                }
            }
        }
    }
}
