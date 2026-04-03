using System.Data;

namespace BhutanStay.Utility.Data;

public class SafeDataReader(IDataReader dataReader) : IDataReader
{
    protected IDataReader DataReader => dataReader;

    public string GetString(string name)
    {
        return GetString(dataReader.GetOrdinal(name));
    }

    public virtual string GetString(int i)
    {
        if (dataReader.IsDBNull(i))
            return string.Empty;

        return dataReader.GetString(i);
    }

    public object GetValue(string name)
    {
        return GetValue(dataReader.GetOrdinal(name));
    }

    public virtual object GetValue(int i)
    {
        if (dataReader.IsDBNull(i))
            return null;

        return dataReader.GetValue(i);
    }

    public virtual byte[] GetLastChangedValue(int i)
    {
        if (dataReader.IsDBNull(i))
            return null;

        return BitConverter.GetBytes(dataReader.GetDateTime(i).Ticks);
    }

    public int GetInt32(string name)
    {
        return GetInt32(dataReader.GetOrdinal(name));
    }

    public virtual int GetInt32(int i)
    {
        if (dataReader.IsDBNull(i))
            return 0;
        return dataReader.GetInt32(i);
    }

    public int? GetNullableInt32(string name)
    {
        return GetNullableInt32(dataReader.GetOrdinal(name));
    }

    public virtual int? GetNullableInt32(int i)
    {
        if (dataReader.IsDBNull(i))
            return null;
        return dataReader.GetInt32(i);
    }

    public double GetDouble(string name)
    {
        return GetDouble(dataReader.GetOrdinal(name));
    }

    public virtual double GetDouble(int i)
    {
        if (dataReader.IsDBNull(i))
            return 0;

        return dataReader.GetDouble(i);
    }

    public double? GetNullableDouble(string name)
    {
        return GetNullableDouble(dataReader.GetOrdinal(name));
    }

    public virtual double? GetNullableDouble(int i)
    {
        if (dataReader.IsDBNull(i))
            return null;

        return dataReader.GetDouble(i);
    }

    public Guid GetGuid(string name)
    {
        return GetGuid(dataReader.GetOrdinal(name));
    }

    public virtual Guid GetGuid(int i)
    {
        if (dataReader.IsDBNull(i))
            return Guid.Empty;

        return dataReader.GetGuid(i);
    }

    public bool Read() => dataReader.Read();

    public bool NextResult() => dataReader.NextResult();

    public void Close() => dataReader.Close();

    public int Depth => dataReader.Depth;

    public int FieldCount => dataReader.FieldCount;

    public bool GetBoolean(string name) => GetBoolean(dataReader.GetOrdinal(name));

    public virtual bool GetBoolean(int i)
    {
        if (dataReader.IsDBNull(i))
            return false;

        return dataReader.GetBoolean(i);
    }

    public bool? GetNullableBoolean(string name)
    {
        return GetNullableBoolean(dataReader.GetOrdinal(name));
    }

    public virtual bool? GetNullableBoolean(int i)
    {
        if (dataReader.IsDBNull(i))
            return null;

        return dataReader.GetBoolean(i);
    }

    public byte GetByte(string name)
    {
        return GetByte(dataReader.GetOrdinal(name));
    }

    public virtual byte GetByte(int i)
    {
        if (dataReader.IsDBNull(i))
            return 0;

        return dataReader.GetByte(i);
    }

    public long GetBytes(string name, long fieldOffset, byte[] buffer, int bufferOffset, int length)
    {
        return GetBytes(dataReader.GetOrdinal(name), fieldOffset, buffer, bufferOffset, length);
    }

    public virtual long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferOffset, int length)
    {
        if (dataReader.IsDBNull(i))
            return 0;

        return dataReader.GetBytes(i, fieldOffset, buffer, bufferOffset, length);
    }

    public char GetChar(string name)
    {
        return GetChar(dataReader.GetOrdinal(name));
    }

    public virtual char GetChar(int i)
    {
        if (dataReader.IsDBNull(i))
            return char.MinValue;

        char[] myChar = new char[1];
        dataReader.GetChars(i, 0, myChar, 0, 1);
        return myChar[0];
    }

    public long GetChars(string name, long fieldOffset, char[] buffer, int bufferOffset, int length)
    {
        return GetChars(dataReader.GetOrdinal(name), fieldOffset, buffer, bufferOffset, length);
    }

    public virtual long GetChars(int i, long fieldOffset, char[] buffer, int bufferOffset, int length)
    {
        if (dataReader.IsDBNull(i))
            return 0;

        return dataReader.GetChars(i, fieldOffset, buffer, bufferOffset, length);
    }

    public IDataReader GetData(string name)
    {
        return GetData(dataReader.GetOrdinal(name));
    }

    public virtual IDataReader GetData(int i)
    {
        return dataReader.GetData(i);
    }

    public string GetDataTypeName(string name)
    {
        return GetDataTypeName(dataReader.GetOrdinal(name));
    }

    public virtual string GetDataTypeName(int i)
    {
        return dataReader.GetDataTypeName(i);
    }

    public virtual DateTime GetDateTime(string name)
    {
        return GetDateTime(dataReader.GetOrdinal(name));
    }

    public virtual DateTime GetDateTime(int i)
    {
        if (dataReader.IsDBNull(i))
            return DateTime.MinValue;

        return dataReader.GetDateTime(i);
    }

    public virtual DateTime? GetNullableDateTime(string name) => GetNullableDateTime(dataReader.GetOrdinal(name));

    public virtual DateTime? GetNullableDateTime(int i)
    {
        if (dataReader.IsDBNull(i))
            return null;

        return dataReader.GetDateTime(i);
    }

    public virtual TimeSpan GetTimeSpan(string name) => GetTimeSpan(dataReader.GetOrdinal(name));

    public virtual TimeSpan GetTimeSpan(int i)
    {
        if (dataReader.IsDBNull(i))
            return TimeSpan.MinValue;

        return (TimeSpan)dataReader.GetValue(i);
    }

    public virtual TimeSpan? GetNullableTimeSpan(string name) => GetNullableTimeSpan(dataReader.GetOrdinal(name));

    public virtual TimeSpan? GetNullableTimeSpan(int i)
    {
        if (dataReader.IsDBNull(i))
            return null;

        return (TimeSpan)dataReader.GetValue(i);
    }

    public decimal GetDecimal(string name) => GetDecimal(dataReader.GetOrdinal(name));

    public virtual decimal GetDecimal(int i)
    {
        if (dataReader.IsDBNull(i))
            return 0;

        return dataReader.GetDecimal(i);
    }

    public decimal? GetNullableDecimal(string name) => GetNullableDecimal(dataReader.GetOrdinal(name));

    public virtual decimal? GetNullableDecimal(int i)
    {
        if (dataReader.IsDBNull(i))
            return null;

        return dataReader.GetDecimal(i);
    }

    public Type GetFieldType(string name)
    {
        return GetFieldType(dataReader.GetOrdinal(name));
    }

    public virtual Type GetFieldType(int i)
    {
        return dataReader.GetFieldType(i);
    }

    public float GetFloat(string name)
    {
        return GetFloat(dataReader.GetOrdinal(name));
    }

    public virtual float GetFloat(int i)
    {
        if (dataReader.IsDBNull(i))
            return 0;
        else
            return dataReader.GetFloat(i);
    }

    public short GetInt16(string name)
    {
        return GetInt16(dataReader.GetOrdinal(name));
    }

    public virtual short GetInt16(int i)
    {
        if (dataReader.IsDBNull(i))
            return 0;
        else
            return dataReader.GetInt16(i);
    }

    public Int64 GetInt64(string name)
    {
        return GetInt64(dataReader.GetOrdinal(name));
    }

    public virtual Int64 GetInt64(int i)
    {
        if (dataReader.IsDBNull(i))
            return 0;
        else
            return dataReader.GetInt64(i);
    }

    public virtual string GetName(int i)
    {
        return dataReader.GetName(i);
    }

    public int GetOrdinal(string name)
    {
        return dataReader.GetOrdinal(name);
    }

    public DataTable GetSchemaTable() => dataReader.GetSchemaTable();

    public int GetValues(object[] values) => dataReader.GetValues(values);

    public bool IsClosed => dataReader.IsClosed;

    public virtual bool IsDBNull(int i)
    {
        return dataReader.IsDBNull(i);
    }

    public virtual bool IsDBNull(string name)
    {
        int index = this.GetOrdinal(name);
        return this.IsDBNull(index);
    }

    public object this[string name]
    {
        get
        {
            object val = dataReader[name];

            if (DBNull.Value.Equals(val))
                return null;

            return val;
        }
    }

    public virtual object this[int i]
    {
        get
        {
            if (dataReader.IsDBNull(i))
                return null;

            return dataReader[i];
        }
    }

    public int RecordsAffected => dataReader.RecordsAffected;

    #region IDisposable Support

    private bool _disposedValue;

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposedValue)
        {
            if (disposing)
            {
                dataReader.Dispose();
            }
        }

        _disposedValue = true;
    }

    public void Dispose()
    {
        // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~SafeDataReader()
    {
        Dispose(false);
    }

    #endregion
}