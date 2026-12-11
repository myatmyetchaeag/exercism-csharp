static class Badge
{
    public static string Print(int? id, string name, string? department)
    {
        string idDisplay = id != null ? $"[{id}] - " : "";
        string departmentDisplay = department ?? "owner";

        return $"{idDisplay}{name} - {departmentDisplay.ToUpper()}";
    }
}
