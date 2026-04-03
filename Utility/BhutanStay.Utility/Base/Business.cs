using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using BhutanStay.Utility.Logging.Logger;

namespace BhutanStay.Utility.Base;

[Serializable]
public abstract class Business<T> : INotifyPropertyChanged, IDisposable, IBusiness where T : Business<T>
{
    private string _message;
    private ErrorList _errorList = ErrorList.NewErrorList();
    
    private Dictionary<string, object> _storage = new();
    private Business<T> _populatedObject;

    #region Standerd Properties

    public virtual Guid Id { get => Get<Guid>(); set => Set(value); }
    public bool IsActive { get => Get<bool>(); set => Set(value); }
    public string TransactedBy { get => Get<string>(); set => Set(value); }
    public DateTime TransactedDate { get => Get<DateTime>(); set => Set(value); }
    public string Remark { get => Get<string>(); set => Set(value); }
    public int Version { get => Get<int>(); set => Set(value); }
    public DateTime LastChanged { get => Get<DateTime>(); set => Set(value); }
    public LogInfo LogInfo { get => Get<LogInfo>(); set => Set(value); }
    public string DocumentNumber { get => Get<string>(); set => Set(value); }
    public bool IsSelected { get => Get<bool>(); set => Set(value); }

    #endregion

    #region Dirty Mechanism

    public bool IsDirty { get; private set; }

    private void MarkObjectStateAsModified<TO>(string name)
    {
        var newValue = Get<TO>(name);
        var oldValue = _populatedObject.Get<TO>(name);

        if (!EqualityComparer<TO>.Default.Equals(newValue, oldValue))
            IsDirty = true;
    }

    #endregion

    #region Get Set Functions

    protected TO Get<TO>([CallerMemberName] string name = null)
    {
        Debug.Assert(name != null, "name != null");

        if (_storage.TryGetValue(name, out var value))
            return value == null ? default : (TO)value;
        
        return default;
    }

    protected void Set<TO>(TO value, [CallerMemberName] string name = null)
    {
        Debug.Assert(name != null, "name != null");
        
        if (Equals(value, Get<TO>(name)))
            return;
        
        _storage[name] = value;
        OnPropertyChanged(name);
    }

    #endregion

    #region Validation Error Mechanisam

    public string Message { get => _message; set => _message = value; }
    public ErrorList ErrorList { get => _errorList; set => _errorList = value; }
    public bool HasErrors => _errorList.Count > 0;

    public bool HasSystemErrors => _errorList.Where(errors => errors.ErrorType == ErrorType.SystemError).ToList().Count > 0;
    public bool HasValidationErrors => _errorList.Where(errors => errors.ErrorType == ErrorType.ValidationError).ToList().Count > 0;

    #endregion

    #region Property Changed notification

    public event PropertyChangedEventHandler PropertyChanged;
    
    protected void OnPropertyChanged([CallerMemberName] string propName = null)
    {
        var handler = PropertyChanged;
        
        if (handler != null)
            handler(this, new PropertyChangedEventArgs(propName));
    }

    #endregion

    #region "Object Deletion Mechanisam"

    public bool IsDeleted { get; set; }
    
    /// <summary>
    /// Marks object for deferred deletion.
    /// </summary>
    public void SoftDelete() { IsDeleted = true; }
    
    /// <summary>
    /// Unmarks object from deferred deletion.
    /// </summary>
    public void SoftUndelete() { IsDeleted = false; }

    #endregion

    #region Cloning Mechanism

    public static TO Clone<TO>(TO obj)
    {
        var json = JsonSerializer.Serialize(obj);
        return JsonSerializer.Deserialize<TO>(json);
    }

    public Business<T> Clone()
    {
        Business<T> retVal = null;
        try
        {
            retVal = Clone(this);
        }
        catch (Exception ex)
        {
            char[] delimiters = ['/'];
            var messageList = ex.Message.Split(delimiters);
            
            ErrorList.Clear();
            
            foreach (var item in messageList)
            {
                if (!string.IsNullOrEmpty(item))
                {
                    var errorMessage = $"Class '{item}' need to be marked with '[Serializable]' attribute";
                    
                    ErrorList.Add(new Error(ErrorType.SystemError, errorMessage));
                }
            }
        }

        return retVal;
    }

    private static List<string> GetNotSerializableContents(Type type)
    {
        var retList = new List<string>();
        
        if (type.IsValueType || type == typeof(string)) 
            return retList;

        if (!IsJsonSerializable(type) && type.Name != "Error")
            retList.Add(type.Name);

        foreach (var propertyInfo in type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
        {
            if (propertyInfo.PropertyType.IsGenericType)
            {
                foreach (var genericArgument in propertyInfo.PropertyType.GetGenericArguments())
                {
                    // base case for circularly referenced properties
                    if (genericArgument == type) 
                        continue;
                    
                    foreach (var item in GetNotSerializableContents(genericArgument))
                    {
                        retList.Add(item);
                    }
                }
            }
            else if (propertyInfo.GetType() != type) // base case for circularly referenced properties
            {
                foreach (var item in GetNotSerializableContents(propertyInfo.PropertyType))
                {
                    retList.Add(item);
                }
            }
        }

        return retList;
    }
    
    private static bool IsJsonSerializable(Type type)
    {
        if (type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal))
            return true;

        if (typeof(Delegate).IsAssignableFrom(type))
            return false;

        if (type.IsAbstract)
            return false;

        if (type.GetConstructor(Type.EmptyTypes) == null && !type.IsValueType)
            return false;

        return true;
    }

    #endregion

    #region Primary Key Retrival

    private static string GetPrimaryKeyName<TO>(TO currentObject)
    {
        var retVal = "Id";
        
        foreach (var prop in currentObject.GetType().GetProperties())
        {
            var attributes = prop.GetCustomAttributes(typeof(KeyAttribute), true);
            
            if (attributes.Length == 1)
            {
                retVal = prop.Name;
                break;
            }
        }

        return retVal;
    }

    public string PrimaryKeyName => GetPrimaryKeyName(this);

    public Guid PrimaryKeyValue
    {
        get
        {
            var primaryKeyValue = Guid.Empty;
            var propertyInfo = GetType().GetProperty(PrimaryKeyName);
            
            if (propertyInfo != null)
                primaryKeyValue = Guid.Parse(propertyInfo.GetValue(this)?.ToString() ?? Guid.Empty.ToString());
            
            return primaryKeyValue;
        }
    }

    #endregion

    #region "Dispose Mechanism"

    private bool _disposed; // to detect redundant calls

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                if (_populatedObject != null)
                {
                    _populatedObject.Dispose();
                    _populatedObject = null;
                }
            }

            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    #endregion
}