using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Registration_OOP
{
    public class Admin:User
    {
        private string _department;
        public string Department
        {
            get { return _department; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _department = value;
                }
                else
                {
                    Console.WriteLine("Department cannot be empty!");
                }
            }
        }

        public Admin(int id, string name, string surname, string email, string password, string department):base(id, name, surname, email, password)
        {
            Department = department;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Name:{Name}, Surname:{Surname}, Email:{Email}, Department:{Department}");
        }

        public override string WelcomeMessage()
        {
            return base.WelcomeMessage() + $", Admin from {Department} Department!";
        }
    }
}
