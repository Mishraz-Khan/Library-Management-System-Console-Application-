using System;

namespace Library_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book[] library_books_storage = new Book[100];

            while (true)
            {
                Console.WriteLine("1.Login as Librarian\n2.Login as Member\n3.Exit");
                int login_user = int.Parse(Console.ReadLine());

                if (login_user == 1)
                {
                    Console.WriteLine("--- Logged In as a Librarian ---");

                    Console.Write("Enter your name: ");
                    string name = Console.ReadLine();

                    Console.Write("Enter your email: ");
                    string email = Console.ReadLine();

                    Console.Write("Enter your phone: ");
                    string phone = Console.ReadLine();

                    Console.Write("Enter your id: ");
                    int id = int.Parse(Console.ReadLine());

                    Librarian librarian = new Librarian(name, email, phone, id);

                    librarian.PrintDetails();

                    Console.WriteLine("------------------");

                    while (true)
                    {
                        Console.WriteLine("1.Add Book\n2.Update Book\n3.Remove Book\n4.View All Books\n5.Logout");
                        int librarian_input = int.Parse(Console.ReadLine());

                        if (librarian_input == 1)
                        {
                            Console.Write("Enter book title: ");
                            string book_title = Console.ReadLine();

                            Console.Write("Enter book ISBN: ");
                            string book_ISBN = Console.ReadLine();

                            Console.Write("Enter book author: ");
                            string book_author = Console.ReadLine();

                            Console.Write("Enter book category: ");
                            string book_category = Console.ReadLine();

                            Console.Write("Enter book availability (true/false): ");
                            bool book_available = Console.ReadLine().ToLower() == "true";

                            Console.Write("Enter book id: ");
                            int book_id = int.Parse(Console.ReadLine());

                            Book book = new Book(book_title, book_ISBN, book_author, book_category, book_available, book_id);
                            librarian.AddBook(book, library_books_storage);
                        }
                        else if (librarian_input == 2)
                        {
                            librarian.UpdateBook(library_books_storage);
                        }
                        else if (librarian_input == 3)
                        {
                            librarian.DeleteBook(library_books_storage);
                        }
                        else if (librarian_input == 4)
                        {
                            librarian.ViewBooks(library_books_storage);
                        }
                        else if (librarian_input == 5)
                        {
                            Console.WriteLine("Logged Out");
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid input... Input must be between 1, 2, 3, 4 or 5.");
                        }
                    }
                }
                else if (login_user == 2)
                {
                    Console.WriteLine("--- Logged In as a Member ---");

                    Console.Write("Enter your name: ");
                    string name = Console.ReadLine();

                    Console.Write("Enter your email: ");
                    string email = Console.ReadLine();

                    Console.Write("Enter your phone: ");
                    string phone = Console.ReadLine();

                    Console.Write("Enter your id: ");
                    int id = int.Parse(Console.ReadLine());

                    Member member = new Member(name, email, phone, id);

                    member.PrintDetails();

                    while (true)
                    {
                        Console.WriteLine("1.Search Book\n2.Borrow Book\n3.Return Book\n4.View Borrowed Books\n5.Logout");
                        int member_input = int.Parse(Console.ReadLine());

                        if (member_input == 1)
                        {
                            member.SearchBook(library_books_storage);
                        }
                        else if (member_input == 2)
                        {
                            member.BorrowBook(library_books_storage);
                        }
                        else if (member_input == 3)
                        {
                            member.ReturnBook(library_books_storage);
                        }
                        else if (member_input == 4)
                        {
                            member.ViewBorrowedBooks();
                        }
                        else if (member_input == 5)
                        {
                            Console.WriteLine("Logged Out");
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid input... Input must be between 1, 2, 3, 4 or 5.");
                        }
                    }
                }
                else if (login_user == 3)
                {
                    Console.WriteLine("Exiting system... Goodbye!");
                    return;
                }
                else
                {
                    Console.WriteLine("Invalid input... Option must be between 1, 2 or 3.");
                }
            }
        }
    }
}
