using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelDiaries.Models
{
    public class VisitedCountry
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(3)]
        public string CountryCode { get; set; }

        [Required]
        [StringLength(20)]
        public string Color { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
