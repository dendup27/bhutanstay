using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BhutanStay.Utility.Base;

[Serializable]
public abstract class BusinessInfo<T> : INotifyPropertyChanged where T : BusinessInfo<T>
{
    #region Standerd Properties

    public Guid Id { get => Get<Guid>(); set => Set(value); }

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public byte[] LastChanged { get => Get<byte[]>(); set => Set(value); }

    public bool IsActive { get => Get<bool>(); set => Set(value); }
    public string TransactedBy { get => Get<string>(); set => Set(value); }
    public DateTime TransactedDate { get => Get<DateTime>(); set => Set(value); }
    public string Remark { get => Get<string>(); set => Set(value); }
    public int Version { get => Get<int>(); set => Set(value); }
    public bool IsSelected { get => Get<bool>(); set => Set(value); }
    public bool IsDeleted { get => Get<bool>(); set => Set(value); }
    public int PageRecordSize { get => Get<int>(); set => Set(value); }
    public int PageCount { get => Get<int>(); set => Set(value); }
    public int CurrentPageNumber { get => Get<int>(); set => Set(value); }

    #endregion

    #region Property Changed notification

    private Dictionary<string, object> _storage = new();
    public event PropertyChangedEventHandler PropertyChanged;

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
        
        OnPropertyChanged(name);
    }

    protected void OnPropertyChanged([CallerMemberName] string propName = null)
    {
        var handler = PropertyChanged;

        if (handler != null)
            handler(this, new PropertyChangedEventArgs(propName));
    }

    #endregion
}

[Serializable]
public abstract class SelectableInfo<T> : BusinessInfo<T> where T : BusinessInfo<T>
{
    public new bool IsSelected { get => Get<bool>(); set => Set(value); }
}