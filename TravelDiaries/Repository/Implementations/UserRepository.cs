using TravelDiaries.Data;
using TravelDiaries.Models;
using TravelDiaries.Repository.Interfaces;

namespace TravelDiaries.Repository.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
        }

        public User? GetByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email);
        }

        public void Save()
        {
            _context.SaveChanges();
        }


        public User? Login(string email,string password)
        {
            return _context.Users.FirstOrDefault(user => user.Email == email && user.PasswordHash == password);
        }
    }
}