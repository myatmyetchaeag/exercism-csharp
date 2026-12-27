public static class PlayAnalyzer
{
    public static string AnalyzeOnField(int shirtNum)
    {
        string onField = string.Empty;
        switch(shirtNum){
            case 1: 
                onField = "goalie";
                break;
            case 2: 
                onField = "left back";
                break;
            case 3:
            case 4:
                onField = "center back";
                break;
            case 5: 
                onField = "right back";
                break;
            case 6: 
            case 7: 
            case 8: 
                onField = "midfielder";
                break;
            case 9: 
                onField = "left wing";
                break;
            case 10: 
                onField = "striker";
                break;
            case 11: 
                onField = "right wing";
                break;
            default: 
                onField = "UNKNOWN";
                break;
        }

        return onField;
    }

    public static string AnalyzeOffField(object report)
    {
        string offField;
        switch(report){
            case int n: 
                offField = $"There are {n} supporters at the match.";
                break;
            case string s:
                offField = s;
                break;
            case Injury injury: 
                offField = $"Oh no! {injury.GetDescription()} Medics are on the field.";
                break;
            case Incident incident:
                offField = incident.GetDescription();
                break;
            case Manager manager:
                offField = manager.Club is null ? manager.Name : $"{manager.Name} ({manager.Club})";
                break;
            default:
                offField = string.Empty;
                break;
        }
        return offField;
    }
}
