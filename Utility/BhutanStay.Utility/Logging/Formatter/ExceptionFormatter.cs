namespace BhutanStay.Utility.Logging;

[Serializable]
public static class ExceptionFormatter
{
    public static string GetMessage(Exception exception)
    {
        string msg = "";

        if (exception == null)
            msg = "Exception formatter can not format null exception.";
        else
        {
            msg = exception.Message;
            
            if (exception.InnerException != null && !string.IsNullOrEmpty(exception.InnerException.Message))
                msg = msg + Environment.NewLine + "Inner Exception : " + exception.InnerException.Message;
            
            msg = msg + Environment.NewLine + "Application or Object : " + exception.Source;
            msg = msg + Environment.NewLine + "Call Stack : " + exception.StackTrace;
            msg = msg + Environment.NewLine + "Exception From : " + exception.TargetSite;
        }

        return msg;
    }
}