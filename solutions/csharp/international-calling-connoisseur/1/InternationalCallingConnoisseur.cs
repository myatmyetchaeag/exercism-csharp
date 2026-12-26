public static class DialingCodes
{
    public static Dictionary<int, string> GetEmptyDictionary() => new Dictionary<int, string>();
    
    public static Dictionary<int, string> GetExistingDictionary()
    {
        return new Dictionary<int, string>{
            {1, "United States of America"}, 
            {55, "Brazil"}, 
            {91, "India"}
        };
    }

    public static Dictionary<int, string> AddCountryToEmptyDictionary(int countryCode, string countryName)
    {
        var countries = GetEmptyDictionary();
        countries[countryCode] = countryName;
        return countries;
    }

    public static Dictionary<int, string> AddCountryToExistingDictionary(
        Dictionary<int, string> existingDictionary, int countryCode, string countryName)
    {
        existingDictionary[countryCode] = countryName;
        return existingDictionary;
    }

    public static string GetCountryNameFromDictionary(
        Dictionary<int, string> existingDictionary, int countryCode)
    {
        if(existingDictionary.ContainsKey(countryCode)){
            return existingDictionary[countryCode];
        }else {
            return string.Empty;
        }
    }

    public static bool CheckCodeExists(Dictionary<int, string> existingDictionary, int countryCode) => existingDictionary.ContainsKey(countryCode);

    public static Dictionary<int, string> UpdateDictionary(
        Dictionary<int, string> existingDictionary, int countryCode, string countryName)
    {
        if(existingDictionary.ContainsKey(countryCode)){
            existingDictionary[countryCode] = countryName;
            return existingDictionary;
        }else{
            return existingDictionary;
        }
    }

    public static Dictionary<int, string> RemoveCountryFromDictionary(
        Dictionary<int, string> existingDictionary, int countryCode)
    {
        existingDictionary.Remove(countryCode);
        return existingDictionary;
    }

    public static string FindLongestCountryName(Dictionary<int, string> existingDictionary)
    {
        if(existingDictionary.Count > 0){
            var longestCountryCode = 0; 
            int maxLength = -1;
    
            foreach(var c in existingDictionary){
                int length = c.Value?.Length ?? 0;
                if (length > maxLength){
                    maxLength = length;
                    longestCountryCode = c.Key;
                }
            }
            return existingDictionary[longestCountryCode];
        }else{
            return string.Empty;
        }
        

        
    }
}