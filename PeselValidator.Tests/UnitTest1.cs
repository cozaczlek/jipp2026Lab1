namespace PeselValidatorTests;

public class PeselValidatorTests
{
    public static TheoryData<string, DateTime, bool> ValidPesels => new()
    {
        { "85112639412", new DateTime(1985, 11, 26), true }
    };

    public static TheoryData<string, DateTime, bool, string> InvalidPesels => new()
    {
        { "90032785163", new DateTime(1990, 3, 27), false, "Invalid control digit" },
        { "97032949586", new DateTime(1997, 3, 30), false, "Date of birth does not match" }
    };

    [Theory]
    [MemberData(nameof(ValidPesels))]
    public void IsValid_WithBirthDate_ShouldReturnTrue_ForValidPesels(string pesel, DateTime birthDate, bool expected)
    {
        // Act
        bool result = PeselValidator.IsValid(pesel, birthDate);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [MemberData(nameof(InvalidPesels))]
    public void IsValid_WithBirthDate_ShouldReturnFalse_ForInvalidPesels(string pesel, DateTime birthDate, bool expected, string reason)
    {
        // Act
        bool result = PeselValidator.IsValid(pesel, birthDate);

        // Assert
        Assert.Equal(expected, result);
    }
}