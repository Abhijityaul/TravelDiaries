using TravelDiaries.Data;
using TravelDiaries.Models;
using TravelDiaries.Repository.Interfaces;

namespace TravelDiaries.Repository.Implementations
{   

    public class userRepository : IUserRepository
    {   
        private readonly ApplicationDbContext _context;

        public userRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        void IUserRepository.Add(User user)
        {
            throw new NotImplementedException();
        }

        User? IUserRepository.GetByEmail(string email)
        {
            throw new NotImplementedException();
        }

        void IUserRepository.Save()
        {
            throw new NotImplementedException();
        }
    }
}
