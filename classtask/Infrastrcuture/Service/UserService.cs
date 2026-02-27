using Domain.IStudentService;
using Domain.Modelse;

namespace Infrastrcuture.Service;

public class UserService : IUserService
{
    List<User> users = [];

    public void AddUSers(User user)
    {
        users.Add(user);
    }


    public void Delete(int id)
    {
        foreach (var user in users)
        {
            if (user.Id == id)
            {
                users.Remove(user);
                return;
            }
        }
    }

    public List<User> GetAllUsers()
    {
        return users;
    }

    public User GetUserById(int id)
    {
        return users.Find(x => x.Id == id) ?? new User();

    }

    public void Update(int id, int age)
    {
        var student = users.Find(x => x.Id == id);
        if (student != null)
        {
            student.Age = age;
        }
        else
        {
            System.Console.WriteLine("not found");
        }

    }
}
