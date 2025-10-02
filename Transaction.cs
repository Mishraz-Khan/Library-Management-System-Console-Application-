using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class Transaction
    {
        public int book_id;
        public int member_id;
        public DateTime date_issued;
        public DateTime due_date;
        public DateTime return_date;
        public double fine;

        public Transaction(int book_id, int member_id, DateTime date_issued, DateTime due_date)
        {
            this.book_id = book_id;
            this.member_id = member_id;
            this.date_issued = date_issued;
            this.due_date = due_date; 
            this.return_date = DateTime.MinValue;
        }


        public void GenerateReceipt()
        {
            Console.WriteLine($"Book ID: {this.book_id}\nMember ID: {this.member_id}\nDate Issued: {this.date_issued}\nDue Date: {this.due_date}");
        }

        public void CalculateFine()
        {
            if (this.return_date > this.due_date)
            {
                int daysLate = (this.return_date - this.due_date).Days;
                this.fine = daysLate * 50;
                Console.WriteLine($"Your total fine is: {this.fine}");
            }
            else
            {
                this.fine = 0;
                Console.WriteLine("You got no fine.");
            }
        }

    }
}
