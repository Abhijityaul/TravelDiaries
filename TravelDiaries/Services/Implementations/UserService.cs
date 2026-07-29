using TravelDiaries.Models;
using TravelDiaries.Repository.Interfaces;
using TravelDiaries.Services.Interfaces;
using TravelDiaries.ViewModels;

namespace TravelDiaries.Services.Implementations
{
    public class UserService : IUserService
    {
        public readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public string Register(User user)
        {
            if (_userRepository.GetByEmail(user.Email) != null)
            {
                return "EMAIL_EXISTS";  
            }

            _userRepository.Add(user);
            _userRepository.Save();

            return "SUCCESS";
        }

        public User? Login(LoginViewModel model)
        {
            return _userRepository.Login(model.Email,model.Password);
        }
    }
}
