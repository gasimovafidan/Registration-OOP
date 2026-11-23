using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registration_OOP
{
    public abstract class User
    {
        private int _id;
        private string _name;
        private string _surname;
        private string _email;
        private string _password;

        public int Id
        {
            get { return _id; }
            set
            {
                if (value >= 0)
                {
                    _id = value;
                }
                else { Console.WriteLine("Id can't be negative!"); }
            }
        }
        public string Name
        {
            get { return _name; }
            set
            {
                if( !string.IsNullOrWhiteSpace(value))
                {
                    _name = value;
                }
            }
        }
        public string Surname 
        { 
            get { return _surname; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _surname = value;
                }
            }
        }
        public string Email
        {
            get { return _email; }
            set
            {
                
                if (ValidateEmail(value))
                {
                    _email = value;
                }
                else
                {
                    Console.WriteLine("Email format is not valid!");
                }
            }
        }
        public string Password
        {
            get { return _password; }
            set
            {
               
                if (ValidatePassword(value))
                {
                    _password = value;
                }
                else { Console.WriteLine("Password is not valid!"); }
            }
        }


        protected User(int id, string name, string surname, string email, string password)
        {
            Id = id;
            Name = name;
            Surname = surname;
            Email = email;
            Password = password;
        }

        public static bool ValidatePassword(string password)
        {
            bool hasUpper=false;
            bool hasSpecial=false;
            if (password.Length < 6)
            {
                return false;
            }
            foreach (char c in password)
            {
                if (char.IsUpper(c))
                {
                    hasUpper = true;
                }
                if (!char.IsLetterOrDigit(c))
                {
                    hasSpecial = true;
                }
            }
            return hasUpper && hasSpecial;
        }

        public static bool ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            if (email.Contains("@") && email.Contains(".com"))
            {
                return true;
            }

            return false;
        }

        public static bool ValidateId(int id)
        {
            if (id > 0)
            {
                return true;
            }

            return false;
        }
        public abstract void DisplayInfo();

        public virtual string WelcomeMessage()
        {
            return "Welcome to registration system";
        }

    }
}
