using System.ComponentModel.DataAnnotations;

namespace TravelDiaries.ViewModels
{
    public class MapViewModel
    {
        [Required(ErrorMessage = "Country Name Required")]
        public string CountryName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a color.")]
        public string Color { get; set; } = string.Empty;
    }
}
