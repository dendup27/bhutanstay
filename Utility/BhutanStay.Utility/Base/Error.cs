namespace BhutanStay.Utility.Base;

[Serializable]
public class Error
{
    public ErrorType ErrorType { get; set; } = ErrorType.ValidationError;
    public string Message { get; set; } = string.Empty;
    public string PropertyName { get; set; } = string.Empty;

    public Error()
    {
    }

    public Error(ErrorType errorType, string message)
    {
        ErrorType = errorType;
        Message = message;
        PropertyName = string.Empty;
    }

    public Error(ErrorType errorType, string message, string memberName)
    {
        ErrorType = errorType;
        Message = message;
        PropertyName = memberName;
    }
}