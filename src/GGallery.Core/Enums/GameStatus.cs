using System.ComponentModel.DataAnnotations;

namespace GGallery.Core.Enums;

public enum GameStatus
{
    [Display(Name = "Pendiente")]
    Backlog,

    [Display(Name = "Jugando")]
    Playing,

    [Display(Name = "Completado")]
    Completed,

    [Display(Name = "Abandonado")]
    Dropped,
}
