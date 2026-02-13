using System;
using System.Collections.Generic;

namespace BookStoreApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Store myStore = new Store();

            
            myStore.Add(new Paper("1", "Csharp Intro", 2021, 200, "Ahmed", 3));
            myStore.Add(new EBook("2", "OOP Simple", 2023, 150, "Mona", "PDF"));
            myStore.Add(new DemoBook("3", "Old Book", 2010, 100, "Khaled"));

            try
            {
                double total = myStore.Buy("1", 2, "user@mail.com", "Giza");
                Console.WriteLine("Paid = " + total);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            myStore.RemoveOld(10);

            Console.ReadKey();
        }
    }

    
    abstract class Book
    {
        public string ISBN;
        public string Title;
        public int Year;
        public double Price;
        public string Author;

        public Book(string isbn, string title, int year, double price, string author)
        {
            ISBN = isbn;
            Title = title;
            Year = year;
            Price = price;
            Author = author;
        }

        public abstract double Buy(int qty, string email, string address);

        public bool IsOld(int years)
        {
            return DateTime.Now.Year - Year > years;
        }
    }

    // Paper book
    class Paper : Book
    {
        public int Stock;

        public Paper(string isbn, string title, int year, double price, string author, int stock)
            : base(isbn, title, year, price, author)
        {
            Stock = stock;
        }

        public override double Buy(int qty, string email, string address)
        {
            if (qty > Stock)
                throw new Exception("No enough copies");

            Stock -= qty;
            Console.WriteLine("Shipping to: " + address);

            return Price * qty;
        }
    }

    // Ebook
    class EBook : Book
    {
        public string Type;

        public EBook(string isbn, string title, int year, double price, string author, string type)
            : base(isbn, title, year, price, author)
        {
            Type = type;
        }

        public override double Buy(int qty, string email, string address)
        {
            Console.WriteLine("Sending file to: " + email);
            return Price * qty;
        }
    }

    // Not for sale
    class DemoBook : Book
    {
        public DemoBook(string isbn, string title, int year, double price, string author)
            : base(isbn, title, year, price, author)
        {
        }

        public override double Buy(int qty, string email, string address)
        {
            throw new Exception("This book is not for sale");
        }
    }

    // Store
    class Store
    {
        List<Book> list = new List<Book>();

        public void Add(Book b)
        {
            list.Add(b);
            Console.WriteLine("Book added");
        }

        public void RemoveOld(int years)
        {
            list.RemoveAll(b => b.IsOld(years));
            Console.WriteLine("Old books removed");
        }

        public double Buy(string isbn, int qty, string email, string address)
        {
            Book b = list.Find(x => x.ISBN == isbn);

            if (b == null)
                throw new Exception("Book not found");

            return b.Buy(qty, email, address);
        }
    }
}