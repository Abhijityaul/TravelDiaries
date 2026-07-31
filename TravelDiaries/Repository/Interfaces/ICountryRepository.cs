using TravelDiaries.Models;

namespace TravelDiaries.Repository.Interfaces
{
    public interface ICountryRepository
    {
        Country? FindCountryByName(string countryName);
    }
}