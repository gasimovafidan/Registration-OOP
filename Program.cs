using Registration_OOP;

//Console.WriteLine("=== Student Registration ===");
Console.WriteLine("=== Admin Registration ===");

Console.Write("Enter Id: ");
int id = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter Name: ");
string name = Console.ReadLine();

Console.Write("Enter Surname: ");
string surname = Console.ReadLine();

string email;

while (true)
{
    Console.Write("Enter Email: ");
    email = Console.ReadLine();

    if (User.ValidateEmail(email))
    {
        break;
    }

    Console.WriteLine("Email format is not valid! Try again.");
}

string password;
while (true)
{
    Console.Write("Enter Password: ");
    password = Console.ReadLine();
    if (User.ValidatePassword(password))
    {
        break;
    }
    Console.WriteLine("Password is not valid! Try again.");
}
//Console.Write("Enter Student Number: ");
//int studentNumber = int.Parse(Console.ReadLine());

//Console.Write("Enter Group: ");
//string group = Console.ReadLine();

//Student student = new Student(
//    id, name, surname, email, password, studentNumber, group
//);
//Console.WriteLine();
//Console.WriteLine(student.WelcomeMessage());
//Console.WriteLine();
//student.DisplayInfo();

Console.Write("Enter Department:");
string department= Console.ReadLine();

Admin admin= new Admin(id, name, surname, email,password,department);
Console.WriteLine();
Console.WriteLine(admin.WelcomeMessage());
Console.WriteLine();
admin.DisplayInfo();
