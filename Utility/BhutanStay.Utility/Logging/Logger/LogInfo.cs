namespace BhutanStay.Utility.Logging.Logger;

[Serializable]
public class LogInfo
{
    public static LogInfo NewLogInfo() => new();
    
    public Guid Id { get; set; }
    public string ApplicationName { get; set; } = "";
    public string ModuleName { get; set; } = "";
    public string Layer { get; set; } = "";
    public string ClassName { get; set; } = "";
    public string MethodName { get; set; } = "";
    public string UserName { get; set; } = "";
}