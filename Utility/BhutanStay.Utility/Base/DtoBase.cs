using BhutanStay.Utility.Logging.Logger;

namespace BhutanStay.Utility.Base;

[Serializable]
public class BaseDto
{
    public Guid Id { get; set; }
    public DateTime LastChanged { get; set; }
    public DateTime TransactedDate { get; set; }
    public LogInfo LogInfo { get; set; }
    public bool IsActive { get; set; }
    public string TransactedBy { get; set; }
    public string Remark { get; set; }
    public int Version { get; set; }
}