namespace CityBike.Core;

public class AgeValidator
{
    public const int AdultAge = 18;

    public bool IsAdult(DateOnly birthDate, DateOnly today)
    {
        var adultCutOffDate = today.AddYears(-AdultAge);

        return birthDate <= adultCutOffDate;
    }
}
