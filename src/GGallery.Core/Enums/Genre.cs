using System.ComponentModel.DataAnnotations;

namespace GGallery.Core.Enums;

public enum Genre
{
    [Display(Name = "Acción")]
    Action,

    [Display(Name = "Aventura")]
    Adventure,

    [Display(Name = "RPG")]
    Rpg,

    [Display(Name = "Shooter")]
    Shooter,

    [Display(Name = "Estrategia")]
    Strategy,

    [Display(Name = "Deportes")]
    Sports,

    [Display(Name = "Carreras")]
    Racing,

    [Display(Name = "Puzzle")]
    Puzzle,

    [Display(Name = "Simulación")]
    Simulation,

    [Display(Name = "Terror")]
    Horror,
}
