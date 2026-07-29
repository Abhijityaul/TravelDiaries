using TravelDiaries.Models;
namespace TravelDiaries.Repository.Interfaces
{
    public interface IUserRepository
    {
        User? GetByEmail(string email);

        void Add(User user);

        void Save();

        User? Login(string email, string password);
    }
}
