using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.HouseDtos
{
    public class UpdateHouseDto
    {
        [Required]
        public string HouseId { get; set; }

        [Required(ErrorMessage = "Başlık zorunludur")]
        [StringLength(150, MinimumLength = 5, ErrorMessage = "Başlık 5 ile 150 karakter arasında olmalıdır")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur")]
        [StringLength(3000, MinimumLength = 20, ErrorMessage = "Açıklama 20 ile 3000 karakter arasında olmalıdır")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Şehir seçimi zorunludur")]
        public string CityId { get; set; }

        [Required(ErrorMessage = "Kategori seçimi zorunludur")]
        public string CategoryId { get; set; }

        [Required(ErrorMessage = "Adres zorunludur")]
        [StringLength(300)]
        public string Address { get; set; }

        [Required(ErrorMessage = "Semt/ilçe zorunludur")]
        [StringLength(100)]
        public string District { get; set; }

        [Required(ErrorMessage = "Gecelik fiyat zorunludur")]
        [Range(typeof(decimal), "1", "1000000", ErrorMessage = "Gecelik fiyat 1 ile 1.000.000 arasında olmalıdır")]
        public decimal PricePerNight { get; set; }

        [Range(1, 50, ErrorMessage = "Misafir kapasitesi 1 ile 50 arasında olmalıdır")]
        public int GuestCapacity { get; set; }

        [Range(0, 30, ErrorMessage = "Yatak odası sayısı 0 ile 30 arasında olmalıdır")]
        public int BedroomCount { get; set; }

        [Range(1, 50, ErrorMessage = "Yatak sayısı 1 ile 50 arasında olmalıdır")]
        public int BedCount { get; set; }

        [Range(0, 20, ErrorMessage = "Banyo sayısı 0 ile 20 arasında olmalıdır")]
        public int BathroomCount { get; set; }

        [Range(1, 10000, ErrorMessage = "Metrekare 1 ile 10.000 arasında olmalıdır")]
        public int SquareMeters { get; set; }

        [Required(ErrorMessage = "Kapak görseli zorunludur")]
        [Url(ErrorMessage = "Geçerli bir URL giriniz")]
        public string ImageUrl { get; set; }

        public List<string> Images { get; set; } = new();
        public List<string> Amenities { get; set; } = new();

        public bool IsActive { get; set; }
    }
}