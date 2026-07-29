using TravelDiaries.Models;
using TravelDiaries.ViewModels;
namespace TravelDiaries.Services.Interfaces
{
    public interface IUserService
    {
        string Register(User user);

        User? Login(LoginViewModel model);
    }
}
