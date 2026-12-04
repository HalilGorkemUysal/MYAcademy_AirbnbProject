using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.CategoryDtos
{
    public class UpdateCategoryDto
    {
        public string CategoryId { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(50, ErrorMessage = "Kategori Adı 50 karakterden fazla olamaz")]
        public string CategoryName { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(250, ErrorMessage = "Açıklama 250 karakterden fazla olamaz")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Lütfen bir ikon seçin.")]
        public string Icon { get; set; }
        [Required]
        public bool IsActive { get; set; }
    }
}
