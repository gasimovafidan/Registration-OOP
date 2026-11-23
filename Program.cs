using Registration_OOP;

Console.Write("How many users do you want to register? ");
int userCount = Convert.ToInt32(Console.ReadLine());

while (userCount <= 0)
{
    Console.WriteLine("User count must be greater than 0!");
    Console.Write("Enter user count again: ");
    userCount = Convert.ToInt32(Console.ReadLine());
}

User[] users = new User[userCount];

for (int i = 0; i < users.Length; i++)
{
    Console.WriteLine($"========== User {i + 1} ==========");
    Console.WriteLine("1. Student");
    Console.WriteLine("2. Admin");
    Console.Write("Choose user type: ");

    int choice = Convert.ToInt32(Console.ReadLine());

    if (choice != 1 && choice != 2)
    {
        Console.WriteLine("Invalid choice! Try again.");
        i--;
        continue;
    }

    Console.Write("Enter Id: ");
    int id = Convert.ToInt32(Console.ReadLine());

    while (!User.ValidateId(id))
    {
        Console.WriteLine("Id must be positive!");
        Console.Write("Enter Id again: ");
        id = Convert.ToInt32(Console.ReadLine());
    }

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
            break;

        Console.WriteLine("Email format is not valid! Try again.");
    }

    string password;

    while (true)
    {
        Console.Write("Enter Password: ");
        password = Console.ReadLine();

        if (User.ValidatePassword(password))
            break;

        Console.WriteLine("Password is not valid! Try again.");
    }

    if (choice == 1)
    {
        Console.WriteLine("=== Student Registration ===");

        Console.Write("Enter Student Number: ");
        int studentNumber = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Group: ");
        string group = Console.ReadLine();

        users[i] = new Student(
            id, name, surname, email, password,
            studentNumber, group
        );
    }
    else if (choice == 2)
    {
        Console.WriteLine("=== Admin Registration ===");

        Console.Write("Enter Department: ");
        string department = Console.ReadLine();

        users[i] = new Admin(
            id, name, surname, email, password, department
        );
    }

    Console.WriteLine("User registered successfully!");
}

Console.WriteLine("========== ALL REGISTERED USERS ==========");

foreach (User user in users)
{
    Console.WriteLine();
    Console.WriteLine(user.WelcomeMessage());
    user.DisplayInfo();
    Console.WriteLine("-----------------------------------");
}
