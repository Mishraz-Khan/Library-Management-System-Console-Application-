using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class Book
    {
        public int book_id;
        public string book_title;
        public string book_ISBN;
        public string book_author;
        public string book_category;
        public bool book_isAvailable;

        public Book(string book_title, string ISBN, string author, string category, bool isAvailable, int book_id)
        {
            this.book_ISBN = ISBN;
            this.book_author = author;
            this.book_category = category;
            this.book_isAvailable = isAvailable;
            this.book_title = book_title;
            this.book_id = book_id;
        }

        public void ShowBooks()
        {
            Console.WriteLine($"Title: {this.book_title} ISBN: {this.book_ISBN} Author: {this.book_author} Category: {this.book_category} Availability: {this.book_isAvailable}, Id: {this.book_id}");
        }


    }
}
