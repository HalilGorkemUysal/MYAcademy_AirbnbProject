using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.AppUserDtos
{
    public class CreateAppUserDto
    {
        [Required(ErrorMessage = "Ad zorunludur")]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Soyad zorunludur")]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required(ErrorMessage = "E-Posta zorunludur")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur")]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Şifre tekrarı zorunludur")]
        [Compare("Password", ErrorMessage = "Şifreler eşleşmiyor")]
        public string ConfirmPassword { get; set; }

        [Phone(ErrorMessage ="Geçerli bir telefon numarası giriniz")]
        [Required(ErrorMessage = "Telefon numarası zorunludur")]
        [MinLength(11,ErrorMessage ="Telefon numaranızı 11 hane olarak giriniz")]
        [MaxLength(11, ErrorMessage = "Telefon numaranızı 11 hane olarak giriniz")]
        public string PhoneNumber { get; set; }
        public string? ProfileImageUrl { get; set; }
    }
}
