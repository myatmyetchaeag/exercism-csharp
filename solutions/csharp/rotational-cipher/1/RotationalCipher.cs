using System.Text;

public static class RotationalCipher
{
    public static string Rotate(string text, int shiftKey)
    {
        var result = new StringBuilder(text.Length);

        foreach (char c in text){
            if( (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') ){
                char offset = c >= 'A' && c <= 'Z' ? 'A' : 'a';
                char rotated = (char)(((c - offset + shiftKey) % 26) + offset);
                result.Append(rotated);
            }else{
                result.Append(c)  ;
            }
        }

        return result.ToString();
    }
}