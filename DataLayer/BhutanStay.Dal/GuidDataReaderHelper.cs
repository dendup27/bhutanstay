using BhutanStay.Utility.Data;

namespace BhutanStay.Dal;

public static class GuidDataReaderHelper
{
    public static Guid ParseGuid(this SafeDataReader dataReader, string columnName)
    {
        return dataReader.GetValue(dataReader.GetOrdinal(columnName)) != null ? new Guid(dataReader.GetValue(dataReader.GetOrdinal(columnName)).ToString()) : Guid.Empty;
    }

    public static Guid? ParseNullableGuid(this SafeDataReader dataReader, string columnName)
    {
        return dataReader.GetValue(dataReader.GetOrdinal(columnName)) != null ? new Guid(dataReader.GetValue(dataReader.GetOrdinal(columnName)).ToString()) : null;
    }
}