using BhutanStay.Utility.Logging.Logger;

namespace BhutanStay.Utility.Base;

[Serializable]
public class BusinessInfoList<T> : List<T> where T : BusinessInfo<T>
{
    private static object _locks = new();
    private static List<T> _list;
    private ErrorList _errorList = ErrorList.NewErrorList();
    private LogInfo _logInfo = new();
    private int _totalRecords;

    public int TotalRecords { get => _totalRecords; set => _totalRecords = value; }
    public ErrorList ErrorList { get => _errorList; set => _errorList = value; }
    public bool HasErrors { get => _errorList.Count > 0; private set { } }

    public bool HasSystemErrors { get { return _errorList.Where(errors => errors.ErrorType == ErrorType.SystemError).ToList().Count > 0; } private set { } }
    public bool HasValidationErrors { get { return _errorList.Where(errors => errors.ErrorType == ErrorType.ValidationError).ToList().Count > 0; } private set { } }

    public LogInfo LogInfo { get => _logInfo; set => _logInfo = value; }
    public static List<T> List { get => _list; set => _list = value; }
    protected static bool IsCached => _list != null;

    public static void InvalidateCache()
    {
        lock (_locks)
        {
            _list = null;
        }
    }

    protected static void SetCache(List<T> list)
    {
        lock (_locks)
        {
            _list = list;
        }
    }

    protected static List<T> RetrieveList() => _list;
}