using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registration_OOP
{
    public class Student:User
    {
        private int _studentNumber;
        private string _group;
        public int StudentNumber
        {
            get { return _studentNumber; }
            set
            {
                if (value > 0)
                {
                    _studentNumber = value;
                }
                else
                {
                    Console.WriteLine("Student number must be positive!");
                }
            }
        }
        public string Group
        {
            get { return _group; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _group = value;
                }
                else
                {
                    Console.WriteLine("Group cannot be empty!");
                }
            }
        }

        public Student(int id, string name, string surname, string email, string password,
            int studentNumber, string group) : base(id, name, surname, email, password)
        {
            StudentNumber = studentNumber;
            Group = group;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Name:{Name}, Surname:{Surname}, Email:{Email}, Student Number:{StudentNumber}, Group:{Group}");
        }

        public override string WelcomeMessage()
        {
            return base.WelcomeMessage()+", Student!";
        }
    }
}
