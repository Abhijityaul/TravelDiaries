using Microsoft.EntityFrameworkCore;
using TravelDiaries.Data;
using TravelDiaries.Models;
using TravelDiaries.Repository.Interfaces;

namespace TravelDiaries.Repository.Implementations
{
    public class CountryRepository : ICountryRepository
    {
        private readonly ApplicationDbContext _context;

        public CountryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Country? FindCountryByName(string countryName)
        {
            return _context.Countries
                .FirstOrDefault(c =>
                    EF.Functions.Like(c.CountryName, $"%{countryName}%"));
        }
    }
}