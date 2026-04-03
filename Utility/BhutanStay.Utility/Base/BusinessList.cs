using BhutanStay.Utility.Logging.Logger;

namespace BhutanStay.Utility.Base;

[Serializable]
public abstract class BusinessList<T> :  List<T> where T : Business<T>
{
    private static object _lock = new object();
    private static List<T> _list;
    private ErrorList _errorList = ErrorList.NewErrorList();
    private LogInfo _logInfo = new LogInfo();

    public ErrorList ErrorList { get => _errorList; set => _errorList = value; }
    public bool HasErrors { get => _errorList.Count > 0; private set { } }
    
    public bool HasSystemErrors { get { return _errorList.Where(errors => errors.ErrorType == ErrorType.SystemError).ToList().Count > 0; } private set { } }
    public bool HasValidationErrors { get { return _errorList.Where(errors => errors.ErrorType == ErrorType.ValidationError).ToList().Count > 0; } private set { } }
    
    public LogInfo LogInfo { get { return _logInfo; } set { _logInfo = value; } }
    public static List<T> List { get => _list; set => _list = value; }

    public static void InvalidateCache()
    {
        lock (_lock)
        {
            _list = null;
        }
    }

    protected static void SetCache(List<T> list)
    {
        lock (_lock)
        {
            _list = list;
        }
    }

    protected static bool IsCached => _list != null;
    protected static List<T> RetrieveList() => _list;
}