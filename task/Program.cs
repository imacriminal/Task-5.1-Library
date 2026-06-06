using System;
using System.Collections.Generic;

namespace Library
{
    class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsAvailable { get; set; } = true;
    }

    class Reader
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    class Program
    {
        static List<Book> books = new List<Book>();
        static List<Reader> readers = new List<Reader>();
        static List<string> issued = new List<string>();

        static int bookId = 1;
        static int readerId = 1;

        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== БИБЛИОТЕКА ===\n");
                Console.WriteLine("1. Добавить книгу");
                Console.WriteLine("2. Добавить читателя");
                Console.WriteLine("3. Выдать книгу");
                Console.WriteLine("4. Вернуть книгу");
                Console.WriteLine("5. Инфо о книге");
                Console.WriteLine("6. Инфо о читателе");
                Console.WriteLine("0. Выход");
                
                Console.Write("\nВыбери: ");
                string choice = Console.ReadLine();

                if (choice == "1") AddBook();
                else if (choice == "2") AddReader();
                else if (choice == "3") IssueBook();
                else if (choice == "4") ReturnBook();
                else if (choice == "5") BookInfo();
                else if (choice == "6") ReaderInfo();
                else if (choice == "0") break;
                else Console.WriteLine("Неверный выбор!");

                Console.WriteLine("\nНажми Enter для продолжения...");
                Console.ReadLine();
            }
        }

        static void AddBook()
        {
            Console.Write("Название: ");
            string title = Console.ReadLine();
            Console.Write("Автор: ");
            string author = Console.ReadLine();

            books.Add(new Book { Id = bookId++, Title = title, Author = author });
            Console.WriteLine("Книга добавлена!");
        }

        static void AddReader()
        {
            Console.Write("ФИО читателя: ");
            string name = Console.ReadLine();
            readers.Add(new Reader { Id = readerId++, Name = name });
            Console.WriteLine("Читатель добавлен!");
        }

        static void IssueBook()
        {
            Console.Write("ID книги: ");
            int bId = int.Parse(Console.ReadLine());
            Console.Write("ID читателя: ");
            int rId = int.Parse(Console.ReadLine());

            Book book = books.Find(b => b.Id == bId);
            if (book != null && book.IsAvailable)
            {
                book.IsAvailable = false;
                issued.Add($"{bId}-{rId}");
                Console.WriteLine("Книга выдана!");
            }
            else Console.WriteLine("Ошибка! Книга не найдена или уже выдана.");
        }

        static void ReturnBook()
        {
            Console.Write("ID книги: ");
            int bId = int.Parse(Console.ReadLine());

            Book book = books.Find(b => b.Id == bId);
            if (book != null && !book.IsAvailable)
            {
                book.IsAvailable = true;
                issued.RemoveAll(x => x.StartsWith(bId + "-"));
                Console.WriteLine("Книга возвращена!");
            }
            else Console.WriteLine("Эта книга не была выдана.");
        }

        static void BookInfo()
        {
            Console.Write("ID книги: ");
            int id = int.Parse(Console.ReadLine());
            Book b = books.Find(x => x.Id == id);
            if (b != null)
                Console.WriteLine($"Книга: {b.Title} | Автор: {b.Author} | Статус: {(b.IsAvailable ? "В наличии" : "Выдана")}");
            else Console.WriteLine("Не найдено");
        }

        static void ReaderInfo()
        {
            Console.Write("ID читателя: ");
            int id = int.Parse(Console.ReadLine());
            Reader r = readers.Find(x => x.Id == id);
            if (r != null)
                Console.WriteLine($"Читатель: {r.Name} (ID: {r.Id})");
            else Console.WriteLine("Не найдено");
        }
    }
}