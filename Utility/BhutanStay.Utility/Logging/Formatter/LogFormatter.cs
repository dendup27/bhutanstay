using BhutanStay.Utility.Logging.Logger;

namespace BhutanStay.Utility.Logging.Formatter;

[Serializable]
public static class LogFormatter
{
    public static string GetFormattedMessage(LogInfo logInfo, string message, string logType)
    {
        var format = "Date";
        
        if (!string.IsNullOrEmpty(format))
            format = "{id} {date} {applicationname} {modulename} {layer} {classname} {methodname} {username} {logtype} '{message}'";

        return format.Replace("{id}", logInfo.Id.ToString())
                .Replace("{date}", DateTime.Now.ToString("yyyyMMdd HH:mm:ss.fff"))
                .Replace("{applicationname}", logInfo.ApplicationName)
                .Replace("{modulename}", logInfo.ModuleName)
                .Replace("{layer}", logInfo.Layer)
                .Replace("{classname}", logInfo.ClassName)
                .Replace("{methodname}", logInfo.MethodName)
                .Replace("{username}", logInfo.UserName)
                .Replace("{logtype}", logType)
                .Replace("{message}", message)
            ;
    }

    public static string GetFormattedMessage(LogInfo logInfo, Exception exception, string logType)
    {
        return GetFormattedMessage(logInfo, ExceptionFormatter.GetMessage(exception), "Error");
    }
}