using TravelDiaries.Models;
using TravelDiaries.Repository.Interfaces;
using TravelDiaries.Services.Interfaces;

namespace TravelDiaries.Services.Implementations
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepository _countryRepository;

        public CountryService(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }
       
        public Country? FindCountryByName(string countryName)
        {
            return _countryRepository.FindCountryByName(countryName);
        }
    }
}
