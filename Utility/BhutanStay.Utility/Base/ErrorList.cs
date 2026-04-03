namespace BhutanStay.Utility.Base;

[Serializable]
public class ErrorList : List<Error>
{
    public static ErrorList NewErrorList() => new();
    
    public string AllMessages()
    {
        var retVal = string.Empty;
        
        foreach (var item in this)
        {
            retVal = retVal + item.Message + Environment.NewLine;
        }

        return retVal;
    }
}