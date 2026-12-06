public static class PhoneNumber
{
    public static (bool IsNewYork, bool IsFake, string LocalNumber) Analyze(string phoneNumber)
    {
        var dialingCode = phoneNumber.Substring(0, 3);
        var prefixCode = phoneNumber.Substring(4, 3);
        var lastDigits = phoneNumber.Substring(8, 4);

        return (dialingCode == "212", prefixCode == "555", lastDigits);
    }

    public static bool IsFake((bool IsNewYork, bool IsFake, string LocalNumber) phoneNumberInfo)
    {
        return phoneNumberInfo.IsFake;
    }
}
