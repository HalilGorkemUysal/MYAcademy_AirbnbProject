using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace MYAcademy_AirbnbProject.Entities
{
    public enum ReviewStatus
    {
        [Display(Name = "Onay Bekliyor")]
        Pending = 0,
        [Display(Name = "Onaylandı")]
        Approved = 1,
        [Display(Name = "Reddedildi")]
        Rejected = 2
    }
}
