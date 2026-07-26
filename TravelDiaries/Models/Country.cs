using System.ComponentModel.DataAnnotations;

namespace TravelDiaries.Models
{
    public class Country
    {
        public int Id { get; set; }

        [Required]
        [StringLength(2)]
        public string CountryCode { get; set; }

        [Required]
        [StringLength(100)]
        public string CountryName { get; set; }
    }
}
