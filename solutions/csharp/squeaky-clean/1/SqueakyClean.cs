using System.Text;

public static class Identifier
{
    public static string Clean(string identifier)
    {
        var result = new  StringBuilder();
        bool capitalizeNext = false;

        foreach(char c in identifier){
            if(c == ' '){
                result.Append('_');
                continue;
            }

            if(char.IsControl(c)){
                result.Append("CTRL");
                continue;
            }

            if(c == '-'){
                capitalizeNext = true;
                continue;
            }

            bool isGreek = c >= 'α' && c <= 'ω';
            if(!char.IsLetter(c) || isGreek){
                continue;
            }

            result.Append(capitalizeNext ? char.ToUpperInvariant(c) : c);

            capitalizeNext = false;
        }

        return result.ToString();
    }
}
