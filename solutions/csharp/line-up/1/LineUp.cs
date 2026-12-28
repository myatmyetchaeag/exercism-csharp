public static class LineUp
{
    public static string Format(string name, int number)
    {
        string suffix  = string.Empty;
        int absNumber = Math.Abs(number);
        int lastTwoDigits = absNumber % 100;

        if (lastTwoDigits == 11 || lastTwoDigits == 12 || lastTwoDigits == 13){
            suffix = "th";
        }else {
            switch (absNumber % 10)
            {
                case 1:
                    suffix = "st";
                    break;
                case 2: 
                    suffix = "nd";
                    break;
                case 3: 
                    suffix = "rd";
                    break;
                default:
                    suffix = "th";
                    break;
            }
        }

        return $"{name}, you are the {number}{suffix} customer we serve today. Thank you!";
        
    }
}
