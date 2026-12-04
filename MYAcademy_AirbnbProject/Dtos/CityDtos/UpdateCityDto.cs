using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.CityDtos
{
    public class UpdateCityDto
    {
        public string CityId { get; set; }

        [Required(ErrorMessage = "Şehir Adı Boş Geçilemez")]
        [StringLength(60, ErrorMessage = "Şehir adı 60 Karakteri geçemez!")]
        public string CityName { get; set; }

        [Required(ErrorMessage = "Ülke Adı Boş Geçilemez")]
        [StringLength(60, ErrorMessage = "Ülke adı 60 Karakteri geçemez!")]
        public string CountryName { get; set; }

        [Required(ErrorMessage = "Açıklama Boş Geçilemez")]
        [StringLength(500, ErrorMessage = "Ülke adı 60 Karakteri geçemez!")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Görsel Yolu Boş Geçilemez")]
        public string ImageUrl { get; set; }
        [Required]
        public bool IsActive { get; set; }


    }
}
