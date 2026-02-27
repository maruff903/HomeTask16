using Domain.Modelse;

namespace Domain.IStudentService;

public interface IUserService
{
    void AddUSers(User user);
    List<User> GetAllUsers();
    void Update(int id, int age);
    void Delete(int id);
    User GetUserById(int id);
}
