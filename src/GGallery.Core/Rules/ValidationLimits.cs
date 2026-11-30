namespace GGallery.Core.Rules;

public static class ValidationLimits
{
    public const int UserNameMaxLength = 30;
    public const int EmailMaxLength = 100;
    public const int TitleMaxLength = 100;
    public const int NotesMaxLength = 500;

    public const int HoursMin = 0;
    public const int HoursMax = 10000;
    public const int HoursPrecision = 6;
    public const int HoursScale = 1;

    public const int RatingMin = 1;
    public const int RatingMax = 10;

    public const int AchievementsMin = 0;
    public const int AchievementsMax = 5000;
}
