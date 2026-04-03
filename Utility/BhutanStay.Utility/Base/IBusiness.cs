namespace BhutanStay.Utility.Base;

public interface IBusiness
{
    ErrorList ErrorList { get; set; }
    bool HasErrors { get; }
    bool HasSystemErrors { get; }
    bool HasValidationErrors { get; }
    Guid Id { get; set; }
    bool IsActive { get; set; }
    bool IsDeleted { get; set; }
    bool IsDirty { get; }
    DateTime LastChanged { get; set; }
}