using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class Member : Person
    {
        private string member_name;
        private string member_email;
        private string member_phone;
        private int member_id;

        private Book[] member_books_storage = new Book[5];
        private Transaction[] transactions_record_storage = new Transaction[100];

        public Member(string member_name, string member_email, string member_phone, int member_id) : base(member_name, member_email, member_phone)
        {
            this.member_name = member_name;
            this.member_email = member_email;
            this.member_phone = member_phone;
            this.member_id = member_id;
        }

        public override void PrintDetails()
        {
            Console.WriteLine($"Member Deails:\nName = {member_name}\nEmail = {member_email}\nPhone = {member_phone}\nId = {member_id}");
        }

        bool AnyBookExist(Book[] books)
        {
            foreach (var item in books)
            {
                if (item != null)
                {
                    return true;
                }
            }
            
            return false;
        }

        public void SearchBook(Book[] books)
        {
            if (!AnyBookExist(books))
            {
                Console.WriteLine("No book available in library.");
                return;
            }

            Console.Write("Enter the ISBN of the book you want: ");
            string book_ISBN = Console.ReadLine();

            foreach (var item in books)
            {
                if (item != null && item.book_ISBN == book_ISBN)
                {
                    item.ShowBooks();
                    return;
                }
            }

            Console.WriteLine("Book not found");

            return;
        }

        public void BorrowBook(Book[] books)
        {
            if (!AnyBookExist(books))
            {
                Console.WriteLine("No book in the library to borrow.");
                return;
            }

            Console.Write("Enter the ISBN of the book you want to borrow: ");
            string book_ISBN = Console.ReadLine();

            for (int i = 0; i < books.Length; i++)
            {
                if (books[i] != null && books[i].book_ISBN == book_ISBN)
                {
                    if (books[i].book_isAvailable == true)
                    {
                        books[i].book_isAvailable = false;
                        for (int j = 0; j < member_books_storage.Length; j++)
                        {
                            if (member_books_storage[j] == null)
                            {
                                member_books_storage[j] = books[i];
                                Console.WriteLine("Book borrowed successfully.");
                                Transaction transaction = new Transaction(member_books_storage[j].book_id, this.member_id, DateTime.Today, DateTime.Today.AddDays(12));
                                transaction.GenerateReceipt();
                                for (int k = 0; k < transactions_record_storage.Length; k++)
                                {
                                    if (transactions_record_storage[k] == null)
                                    {
                                        transactions_record_storage[k] = transaction;
                                        return;
                                    }
                                }
                                Console.WriteLine("Storge is full...");
                                return;
                            }
                        }

                        Console.WriteLine("You cannot borrow more books. Storage full.");
                    }
                    else
                    {
                        Console.WriteLine("Book is already borrowed.");
                    }

                    return;
                }
            }

        }

        public void ReturnBook(Book[] books)
        {
            if (!AnyBookExist(member_books_storage))
            {
                Console.WriteLine("You haven’t borrowed any book.");
                return;
            }

            Console.Write("Enter the ISBN of the book you want to return: ");
            string book_ISBN = Console.ReadLine();

            for (int i = 0; i < member_books_storage.Length; i++)
            {
                if (member_books_storage[i] != null && member_books_storage[i].book_ISBN == book_ISBN)
                {
                    int returnedBookId = member_books_storage[i].book_id; // ✅ store book id before removing
                    member_books_storage[i] = null;

                    for (int j = 0; j < books.Length; j++)
                    {
                        if (books[j] != null && books[j].book_ISBN == book_ISBN)
                        {
                            books[j].book_isAvailable = true;
                            break;
                        }
                    }

                    Console.WriteLine("Book returned successfully.");

                    for (int t = 0; t < transactions_record_storage.Length; t++)
                    {
                        if (transactions_record_storage[t] != null &&
                            transactions_record_storage[t].book_id == returnedBookId &&
                            transactions_record_storage[t].member_id == this.member_id)
                        {
                            transactions_record_storage[t].return_date = DateTime.Today;
                            transactions_record_storage[t].CalculateFine();
                            break;
                        }
                    }

                    return;
                }
            }

            Console.WriteLine("You haven’t borrowed this book.");
        }


        public void ViewBorrowedBooks()
        {
            if (!AnyBookExist(member_books_storage))
            {
                Console.WriteLine("You haven’t borrowed any books.");
                return;
            }

            for (int i = 0; i < member_books_storage.Length; i++)
            {
                if (member_books_storage[i] != null)
                {   
                    Console.WriteLine($"Author: {member_books_storage[i].book_author}\nTitle: {member_books_storage[i].book_title}\nISBN: {member_books_storage[i].book_ISBN}\nCategory: {member_books_storage[i].book_category}");
                    Console.WriteLine("-----------------------------");
                }
            }

        }

    }
}
