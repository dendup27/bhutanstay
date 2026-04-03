namespace BhutanStay.Utility.Logging.Logger;

[Serializable]
public class LogManager
{
    private static ILogger _currentLogger;

    public static ILogger GetLogger()
    {
        if (_currentLogger == null)
        {
            var loggerTypeName = string.Empty;

            if (!string.IsNullOrEmpty(loggerTypeName))
                _currentLogger = new FileLogger();
            else
            {
                var loggerType = Type.GetType(loggerTypeName);

                if (loggerType != null)
                    _currentLogger = (ILogger)Activator.CreateInstance(loggerType);
                else
                    _currentLogger = new FileLogger();
            }
        }

        return _currentLogger;
    }
}