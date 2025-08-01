using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using static Projet.Domain;

namespace Projet
{
    public class Interface
    {
        public interface IRepository<T>
        {
            void Add(T item);
            void Remove(T item);
            T GetById(int id);
            List<T> GetAll();
        }
        public interface IUserActions
        {
            void Login(StringBuilder username, StringBuilder password);
            void Logout();
        }
        public interface IBorrowable
        {
            void Borrow();
            void Return();
        }
        public abstract class BaseEntity
        {
            public int Id { get; set; }
            public DateTime CreatedAt { get; set; }
            protected BaseEntity()
            {
                CreatedAt = DateTime.Now;
            }
        }
        public class BookRepository : IRepository<Book>
        {
            private List<Book> books = new List<Book>();
            public void Add(Book item)
            {
                books.Add(item);
            }
            public void Remove(Book item)
            {
                books.Remove(item);
            }
            public Book GetById(int id)
            {
                return books.FirstOrDefault(GetById => GetById.Id == id);
            }
            public List<Book> GetAll()
            {
                return books;
            }
            
        }

        public class UserRepository : IRepository<User>
        {
            private List<User> users=new List<User>();
            public void Add(User user)
            {
                users.Add(user);
            }
            public void Remove(User user)
            {
                users.Remove(user);
            }
            public User GetById(int id)
            {
                return users.FirstOrDefault(GetById => GetById.id == id);
            }
            public List<User> GetAll()
            {
                return users;
            }

        }
        public class ReviewRepository : IRepository<Review>
        {
            private List<Review> reviews = new List<Review>();  
            public void Add(Review item)
            {
                reviews.Add(item);
            }
            public void Remove(Review item)
            {
                reviews.Remove(item);
            }
            public Review GetById(int id)
            {
                return reviews.FirstOrDefault(GetById => GetById.Id == id);
            }
            public List<Review> GetAll()
            {
                return reviews;
            }
        }
        public abstract class Notifaction
        {
            public StringBuilder Gmail { get; set; }
            public StringBuilder Sms { get; set; }

            public void SendEmail(StringBuilder mail)
            {
                Console.WriteLine(mail);
            }
            public void SendSMS(StringBuilder Sms)
            {
                Console.WriteLine(Sms);
            }
        }

        public class SearchService :Book
        {
            private List<Book> books = new List<Book>();  
           public void SearchBooks(StringBuilder stringBuilder)
            {
                foreach (var book in books)
                {
                    if (book.Title == stringBuilder)
                    {
                        Console.WriteLine( "Author"+book.Author  + " Title"+book.Title);
                    }
                    
                }
            }
            public void SearchAuthor(StringBuilder Name)
            {
                foreach (var book in books)
                {
                    if (book.Author == Name)
                    {
                        Console.WriteLine("Author" + book.Author + " Title" + book.Title);
                    }

                }

            }
            
        }


    }
}
