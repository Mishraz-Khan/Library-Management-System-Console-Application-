using System;

namespace Library_Management_System
{
    public class Librarian : Person
    {
        private string librarian_name;
        private string librarian_email;
        private string librarian_phone;
        private int librarian_id;
        public Librarian(string librarian_name, string librarian_email, string librarian_phone, int librarian_id) : base(librarian_name, librarian_email, librarian_phone)
        {
            this.librarian_name = librarian_name;
            this.librarian_email = librarian_email;
            this.librarian_phone = librarian_phone;
            this.librarian_id = librarian_id;
        }

        public override void PrintDetails()
        {
            Console.WriteLine($"Librarian Deails:\nName = {librarian_name}\nEmail = {librarian_email}\nPhone = {librarian_phone}\nId = {librarian_id}");
        }

        bool AnyBookExist(Book[] library)
        {
            foreach (var item in library)
            {
                if (item != null) return true;
            }
            return false;
        }

        public void AddBook(Book b, Book[] library)
        {
            bool added = false;

            for (int i = 0; i < library.Length; i++)
            {
                if (library[i] == null)
                {
                    library[i] = b;
                    Console.WriteLine("Book Added Successfully!");
                    added = true;
                    break;
                }
            }

            if (!added)
            {
                Console.WriteLine("Storage Full! Cannot add more books.");
            }
        }

        public void UpdateBook(Book[] library)
        {
            if (!AnyBookExist(library))
            {
                Console.WriteLine("No books to update. Please add a book first.");
                return;
            }

            Console.Write("Enter ISBN of the book you want to update: ");
            string isbn = Console.ReadLine();

            foreach (var item in library)
            {
                if (item != null && item.book_ISBN == isbn)
                {
                    Console.WriteLine("What do you want to update?");
                    Console.WriteLine("1.Title\n2.ISBN\n3.Author\n4.Category\n5.id\n6.All\n7.Exit");

                    int choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            Console.Write("Enter new Title: ");
                            item.book_title = Console.ReadLine();
                            break;
                        case 2:
                            Console.Write("Enter new ISBN: ");
                            item.book_ISBN = Console.ReadLine();
                            break;
                        case 3:
                            Console.Write("Enter new Author: ");
                            item.book_author = Console.ReadLine();
                            break;
                        case 4:
                            Console.Write("Enter new Category: ");
                            item.book_category = Console.ReadLine();
                            break;
                        case 5:
                            Console.Write("Enter new id: ");
                            item.book_id = int.Parse(Console.ReadLine());
                            break;
                        case 6:
                            Console.Write("Enter new Title: ");
                            item.book_title = Console.ReadLine();
                            Console.Write("Enter new ISBN: ");
                            item.book_ISBN = Console.ReadLine();
                            Console.Write("Enter new Author: ");
                            item.book_author = Console.ReadLine();
                            Console.Write("Enter new Category: ");
                            item.book_category = Console.ReadLine();
                            break;
                        case 7:
                            return;
                        default:
                            Console.WriteLine("Invalid option!");
                            break;
                    }

                    Console.WriteLine("Book updated successfully!");
                    return;
                }
            }

            Console.WriteLine("No book found with that ISBN.");
        }

        public void DeleteBook(Book[] library)
        {
            if (!AnyBookExist(library))
            {
                Console.WriteLine("No books to remove. Please add a book first.");
                return;
            }

            Console.Write("Enter ISBN of the book you want to remove: ");
            string isbn = Console.ReadLine();

            for (int i = 0; i < library.Length; i++)
            {
                if (library[i] != null && library[i].book_ISBN == isbn)
                {
                    library[i] = null;
                    Console.WriteLine("Book Removed.");
                    return;
                }
            }
            Console.WriteLine("No book found with that ISBN.");
        }

        public void ViewBooks(Book[] library)
        {
            if (!AnyBookExist(library))
            {
                Console.WriteLine("No books in the library!");
                return;
            }

            foreach (var item in library)
            {
                if (item != null)
                {
                    item.ShowBooks();
                }
            }
        }
    }
}
