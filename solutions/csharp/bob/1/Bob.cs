public static class Bob
{
    public static string Response(string statement)
    {
        string response = string.Empty;

        switch (statement?.TrimEnd()){
            case null or "":
                response = "Fine. Be that way!";
                break;
            case string s when IsAllCaps(s) && s.TrimEnd().EndsWith("?"):
                response = "Calm down, I know what I'm doing!";
                break;
            case string s when s.TrimEnd().EndsWith("?"):
                response = "Sure.";
                break;
            case string s when IsAllCaps(s):
                response = "Whoa, chill out!";
                break;
            default:
                response = "Whatever.";
                break;
        }

        return response;
    }

    public static bool IsAllCaps(string s){
        bool hasLetter = false;
        foreach (char c in s){
            if (char.IsLower(c)) return false;
            if (char.IsUpper(c)) hasLetter = true;
        }
        return hasLetter;
    }
}