using TravelDiaries.Models;

namespace TravelDiaries.Services.Interfaces
{
    public interface ICountryService
    {
            Country? FindCountryByName(string countryName);
    }
}
