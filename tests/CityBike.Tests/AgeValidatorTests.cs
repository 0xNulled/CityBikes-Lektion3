using System.Dynamic;
using CityBike.Core;
using Xunit; 

namespace CityBike.Tests; 

public class AgeValidatorTests
{
    private readonly AgeValidator _ageValidator = new();

    [Fact]
    public void AgeValidator_Turns18Tomorrow_ReturnsFalse()
    {
        var todaysDate = new DateOnly(2026, 3, 19);
        var birthDateTomorrow = new DateOnly(2008, 3 ,20);

        var result = _ageValidator.IsAdult(birthDateTomorrow, todaysDate);

        Assert.False(result);
    }

    [Fact]
    public void AgeValidator_Turned18Today_ReturnsTrue()
    {
        var todaysDate = new DateOnly(2026, 3, 19);
        var birthDateToday = new DateOnly(2008, 3, 19);

        var result = _ageValidator.IsAdult(birthDateToday, todaysDate);

        Assert.True(result);
    }

    [Fact]
    public void AgeValidator_Turned18Yesterday_ReturnsTrue()
    {
        var todaysDate = new DateOnly(2026, 3, 19);
        var birthDateToday = new DateOnly(2008, 3, 18);

        var result = _ageValidator.IsAdult(birthDateToday, todaysDate);

        Assert.True(result);
    }
}