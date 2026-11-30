using System.ComponentModel.DataAnnotations;

namespace GGallery.Core.Enums;

public enum Platform
{
    [Display(Name = "PC")]
    PC,

    [Display(Name = "PlayStation")]
    PlayStation,

    [Display(Name = "Xbox")]
    Xbox,

    [Display(Name = "Nintendo Switch")]
    NintendoSwitch,

    [Display(Name = "Móvil")]
    Mobile,

    [Display(Name = "Otra")]
    Other,
}
