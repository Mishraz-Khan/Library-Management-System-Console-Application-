using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public abstract class Person
    {
        string person_name;
        string person_email;
        string person_phone;

        public Person(string person_name, string person_email, string person_phone)
        {
            this.person_name = person_name;
            this.person_email = person_email;
            this.person_phone = person_phone;
        }

        public abstract void PrintDetails();

    }
}
