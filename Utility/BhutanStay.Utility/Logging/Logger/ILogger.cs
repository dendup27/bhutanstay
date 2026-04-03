namespace BhutanStay.Utility.Logging.Logger;

public interface ILogger
{
    void LogError(LogInfo logInfo, string message, string methodName = "");

    void LogError(LogInfo logInfo, Exception exception, string methodName = "");

    void LogInformation(LogInfo logInfo, string message, string methodName = "");

    void LogWarning(LogInfo logInfo, string message, string methodName = "");
}