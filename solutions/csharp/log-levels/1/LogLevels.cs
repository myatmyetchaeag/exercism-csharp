static class LogLine
{
    public static string Message(string logLine)
    {
        int startPos = logLine.IndexOf(":") + 2;
        return logLine.Substring(startPos).Trim();
    }

    public static string LogLevel(string logLine)
    {
        int startPos = logLine.IndexOf("[") + 1;
        int endPos = logLine.IndexOf("]") - 1;

        return logLine.Substring(startPos, endPos).ToLower();
    }

    public static string Reformat(string logLine)
    {
        string message = LogLine.Message(logLine);
        string logLevel = LogLine.LogLevel(logLine);

        return $"{message} ({logLevel})";
    }
}
