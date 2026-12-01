using System.Dynamic;
using CityBike.Core;
using Xunit; 

namespace CityBike.Tests; 

public class EmailValidatorTests
{
    private readonly EmailValidator _emailValidator = new();

    [Fact]
    public void EmailValidator_CorrectEmail_ReturnsTrue()
    {
        var email = "anna@stad.se";

        var result = _emailValidator.IsValid(email);

        Assert.True(result);
    }

    [Theory]
    [InlineData("anna@")]
    [InlineData("anna@.")]
    [InlineData("@stad.se")]
    [InlineData("")]
    public void EmailValidator_MissingEmailSections_ReturnsFalse(string? test_email)
    {
        var email = test_email;

        var result = _emailValidator.IsValid(email);

        Assert.False(result);
    }
}