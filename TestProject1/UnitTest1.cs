using Shouldly;


namespace PeselValidatorTests;

public class PeselValidatorTests
{
    public static TheoryData<string, DateTime, bool> ValidPesels => new()
    {
        { "85112639412", new DateTime(1985, 11, 26), true },
        { "32283066792", new DateTime(2032, 08, 30), true }
    };

    public static TheoryData<string, DateTime, bool, string> InvalidPesels => new()
    {
        { "90032785163", new DateTime(1990, 3, 27), false, "Invalid control digit" },
        { "97032949586", new DateTime(1997, 3, 30), false, "Date of birth does not match" },
        { "123", new DateTime(2000, 1, 1), false, "Too short" }
    };

    public static TheoryData<string?, DateTime, bool, bool, string> EdgeCases => new()
    {
//False
        { null, new DateTime(1985, 11, 26), true, false, "pesel null" },
        { "", new DateTime(1985, 11, 26), true, false, "pusty pesel" },
        { "           ", new DateTime(1985, 11, 26), true, false, "pesel ze spacjami" },
        { "8511263941212", new DateTime(1985, 11, 26), true, false, "zbyt długi pesel" },
        { "3228306679", new DateTime(2032, 08, 30), true, false, "zbyt krótki pesel" },
        { "85112639412A", new DateTime(1985, 11, 26), true, false, "pesel zawiera literę" },
        { "85112-39412", new DateTime(1985, 11, 26), true, false, "pesel zawiera myślnik" },
        { "8511263941O", new DateTime(1985, 11, 26), true, false, "pesel zawiera znak niebędący cyfrą" },
        { "85112639413", new DateTime(1985, 11, 26), true, false, "błędna cyfra kontrolna (zmieniona ostatnia)" },
        { "00000000000", new DateTime(1900, 01, 01), true, false, "same zera (niepoprawna suma kontrolna)" },
        { "85132639412", new DateTime(1985, 11, 26), true, false, "miesiąc 13 w kodowaniu PESEL (nieobsługiwany zakres)" },
        { "85002639412", new DateTime(1985, 11, 26), true, false, "miesiąc 00 w kodowaniu PESEL (nieobsługiwany zakres)" },
        { "85992639412", new DateTime(1985, 11, 26), true, false, "miesiąc 99 w kodowaniu PESEL (nieobsługiwany zakres)" },
        { "85110039412", new DateTime(1985, 11, 26), true, false, "dzień 00 w kodowaniu PESEL (DateTime out of range)" },
        { "85113239412", new DateTime(1985, 11, 26), true, false, "dzień 32 w kodowaniu PESEL (DateTime out of range)" },
        { "99023012345", new DateTime(1999, 02, 28), true, false, "data 30.02 w PESEL (DateTime out of range)" },
        { "99043112345", new DateTime(1999, 04, 30), true, false, "data 31.04 w PESEL (DateTime out of range)" },
        { "01022912345", new DateTime(1901, 02, 28), true, false, "29.02 w roku nieprzestępnym (DateTime out of range)" },
        { "00222912345", new DateTime(2000, 02, 29), true, false, "29.02.2000 (wymaga poprawnej cyfry kontrolnej)" },
        { "85112639412", new DateTime(1985, 11, 25), true, false, "data urodzenia niezgodna z PESEL (dzień -1)" },
        { "85112639412", new DateTime(1985, 12, 26), true, false, "data urodzenia niezgodna z PESEL (miesiąc inny)" },
        { "85112639412", new DateTime(1984, 11, 26), true, false, "data urodzenia niezgodna z PESEL (rok inny)" },
        { "85112639412", new DateTime(1985, 11, 26), false, false, "płeć niezgodna z PESEL (oczekiwano kobieta)" },
        { "32283066790", new DateTime(2032, 08, 30), true, false, "przyszła data urodzenia (biznesowy edge case)" },
        //True
        { "44051401458", new DateTime(1944, 05, 14), true, true, "poprawny PESEL mężczyzna 1900-1999" },
        { "02311354577", new DateTime(2002, 11, 13), true, true, "poprawny PESEL mężczyzna 2000-2099 (miesiąc +20)" },
        { "02311331622", new DateTime(2002, 11, 13), false, true, "poprawny PESEL kobieta 2000-2099 (parzysta cyfra płci)" },
        { "08822947200", new DateTime(1808, 02, 29), false, true, "poprawny PESEL kobieta 1800-1899 (miesiąc +80, rok przestępny)" },
        { "00222954671", new DateTime(2000, 02, 29), true, true, "poprawny PESEL 29.02.2000 (rok przestępny)" }
    };


[Theory]
    [MemberData(nameof(ValidPesels))]
    public void ValidPesel_Should_Return_True(string pesel, DateTime birthDate, bool isMale)
    {
        var result = PeselValidator.IsValid(pesel, birthDate, isMale);
        
        Assert.True(result);
    }

    [Theory]
    [MemberData(nameof(InvalidPesels))]
    public void ValidPesel_Should_Return_False(string pesel, DateTime birthDate, bool isMale, string reason)
    {
        var restult = PeselValidator.IsValid(pesel, birthDate, isMale);
        
        Assert.False(restult, reason);
    }

    [Theory]
    [MemberData(nameof(EdgeCases))]
    public void ValidPesel_Edge_Cases(string? pesel, DateTime birthDate, bool isMale, bool expected, string reason)
    {
        var result = PeselValidator.IsValid(pesel, birthDate, isMale);

        result.ShouldBe(expected, reason);
    }

}
//s