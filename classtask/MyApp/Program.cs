

using Domain.IStudentService;
using Domain.Modelse;
using Infrastrcuture.Service;


IUserService service = new UserService();

while (true)
{
    Console.WriteLine("\n1. Add User");
    Console.WriteLine("2. Show All Users");
    Console.WriteLine("3. Delete User");
    Console.WriteLine("4. Update User");
    Console.WriteLine("5. Exit");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Id: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Surname: ");
            string surname = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Age: ");
            int age = int.Parse(Console.ReadLine());

            service.AddUSers(new User() { Id = id, Name = name, Age = age });
            break;


        case "2":
            var users = service.GetAllUsers();

            if (users.Count == 0)
            {
                Console.WriteLine("No users found.");
            }
            else
            {
                foreach (var user in users)
                {
                    Console.WriteLine(
                        $"Id: {user.Id}, Name: {user.Name}, " +
                        $"Surname: {user.Surname}, Email: {user.Email}, Age: {user.Age}"
                    );
                }
            }
            break;

        case "3":
            Console.Write("Enter Id to delete: ");
            int deleteId = int.Parse(Console.ReadLine());
            service.Delete(deleteId);
            break;

        case "4":
            Console.Write("Enter Id to update: ");
            int updateId = int.Parse(Console.ReadLine());

            var existingUser = service.GetUserById(updateId);

            if (existingUser == null)
            {
                Console.WriteLine("User not found!");
                break;
            }

            Console.Write("New Name: ");
            string newName = Console.ReadLine();

            Console.Write("New Surname: ");
            string newSurname = Console.ReadLine();

            Console.Write("New Email: ");
            string newEmail = Console.ReadLine();

            Console.Write("New Age: ");
            int newAge = int.Parse(Console.ReadLine());

            System.Console.WriteLine("Enter student id: ");
            var s_id = Convert.ToInt32(Console.ReadLine());
            System.Console.WriteLine("Enter student new age: ");
            var n_age = Convert.ToInt32(Console.ReadLine());
            service.Update(s_id, n_age);
            break;


            Console.WriteLine("User updated!");
            break;

        case "5":
            return;

        default:
            Console.WriteLine("Invalid choice!");
            break;
    }
}

