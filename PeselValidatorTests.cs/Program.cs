public static class PeselValidator
{
    public static bool isValid(string pesel)
    {
        if (string.IsNullOrEmpty(pesel) || pesel.Length != 11 || !pesel.All(char.IsDigit))
            return false;
            
        int[] weights = { 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };

        int sum = 0;
        
        for(int i =0; i < 10; i++)
        {
            sum += (pesel[i] - '0') * weights[i];
        }
       
        int controlDigit = (10 - (sum % 10)) % 10;
        return controlDigit == (pesel[10] - '0');
    }

    public static bool IsValid(string pesel, DateTime birthDate)
    {
        if (!isValid(pesel))
            return false;

        int yy = int.Parse(pesel.Substring(0, 2));
        int mm = int.Parse(pesel.Substring(2, 2));
        int dd = int.Parse(pesel.Substring(4, 2));

        int century;
        if (mm >= 1 && mm <= 12) century = 1900;
        else if (mm >= 21 && mm <= 32)
        {
            century = 2000;
            mm -= 20;
        }
        else if (mm >= 41 && mm <= 52)
        {
            century = 2100;
            mm -= 40;
        }
        else if (mm >= 61 && mm <= 72)
        {
            century = 2200;
            mm -= 60;
        }
        else if (mm >= 81 && mm <= 92)
        {
            century = 1800;
            mm -= 80;
        }
        else return false;

        try
        {
            var decoded = new DateTime(century + yy, mm, dd);
            return decoded.Date == birthDate.Date;
        }
        catch
        {
            return false;
        }
    }

    public static bool IsValid(string pesel, bool isMale)
    {
        if(!isValid(pesel))
            return false;
        int gender = pesel[9] - '0';
        return isMale ? (gender % 2 != 0) : (gender % 2 == 0);
    }
    public static bool IsValid(string pesel, DateTime birthDate, bool isMale)
    {
        return IsValid(pesel, birthDate) && IsValid(pesel, isMale);
    }
}