public static class Languages
{
    public static List<string> NewList() => new List<string>();

    public static List<string> GetExistingLanguages() => ["C#", "Clojure", "Elm"];

    public static List<string> AddLanguage(List<string> languages, string language) {
        languages.Add(language);
        return languages;
    } 

    public static int CountLanguages(List<string> languages) => languages.Count;

    public static bool HasLanguage(List<string> languages, string language) => languages.Contains(language);

    public static List<string> ReverseList(List<string> languages) {
        languages.Reverse();
        return languages;
    } 

    public static bool IsExciting(List<string> languages) {
        bool isExciting = false;
        if(languages.Count > 0 && languages.Count < 4){
            if(languages[0] == "C#" || languages[1] == "C#"){
                isExciting = true;
            }
        }else{
            isExciting = false;
        }

        return isExciting;
    }

    public static List<string> RemoveLanguage(List<string> languages, string language) {
        languages.Remove(language);
        return languages;
    } 

    public static bool IsUnique(List<string> languages) => languages.Distinct().Count() == languages.Count;
}
