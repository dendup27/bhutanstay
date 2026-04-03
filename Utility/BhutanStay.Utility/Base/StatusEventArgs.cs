namespace BhutanStay.Utility.Base;

[Serializable]
public class StatusEventArgs : EventArgs
{
    public string Status { get; private set; }
    public string Message { get; private set; }
    public Exception Exception { get; private set; }

    public StatusEventArgs(string status, string message)
    {
        Status = status;
        Message = message;
    }

    public StatusEventArgs(string status, string message, Exception exception)
    {
        Status = status;
        Message = message;
        Exception = exception;
    }
}