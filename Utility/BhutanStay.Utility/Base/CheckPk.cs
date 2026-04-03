namespace BhutanStay.Utility.Base;

internal static class CheckPk
{
    internal static bool IsEmpty(Guid primaryKeyValue) => primaryKeyValue == Guid.Empty;

    internal static bool IsEmpty(int primaryKeyValue) => primaryKeyValue == 0;

    internal static bool IsEmpty(long primaryKeyValue) => primaryKeyValue == 0;
}