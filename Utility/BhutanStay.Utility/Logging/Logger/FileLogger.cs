using System.Runtime.CompilerServices;
using Microsoft.Extensions.Configuration;

namespace BhutanStay.Utility.Logging.Logger;

[Serializable]
public class FileLogger : ILogger
{
    public string FilePath;
    private ReaderWriterLockSlim _lockObj = new();
    private IConfiguration _configuration;

    public FileLogger()
    {
    }
    
    public FileLogger(string filePath)
    {
        FilePath = filePath;
    }

    public FileLogger(IConfiguration configuration, string filePath)
    {
        _configuration = configuration;
        FilePath = filePath;
        _configuration.GetSection("LoggerFilePath");
    }

    public void LogInformation(LogInfo logInfo, string message, [CallerMemberName] string methodName = "")
    {
        if (string.IsNullOrEmpty(logInfo.MethodName) && !string.IsNullOrEmpty(methodName))
            logInfo.MethodName = methodName;
    }

    public void LogError(LogInfo logInfo, string message, [CallerMemberName] string methodName = "")
    {
        if (string.IsNullOrEmpty(logInfo.MethodName) && !string.IsNullOrEmpty(methodName))
            logInfo.MethodName = methodName;
    }

    public void LogError(LogInfo logInfo, Exception exception, [CallerMemberName] string methodName = "")
    {
        if (string.IsNullOrEmpty(logInfo.MethodName) && (!string.IsNullOrEmpty(methodName)))
            logInfo.MethodName = methodName;
    }

    public void LogWarning(LogInfo logInfo, string message, [CallerMemberName] string methodName = "")
    {
        if (string.IsNullOrEmpty(logInfo.MethodName) && (!string.IsNullOrEmpty(methodName)))
            logInfo.MethodName = methodName;
    }

    private void WriteLog(string message)
    {
        using (var streamWriter = new StreamWriter(FilePath, append: true))
        {
            streamWriter.WriteLine(message);
            streamWriter.Close();
        }

        _lockObj.ExitWriteLock();
    }
}