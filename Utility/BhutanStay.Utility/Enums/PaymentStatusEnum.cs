using System.ComponentModel.DataAnnotations;

namespace BhutanStay.Utility.Enums;

public enum PaymentStatusEnum
{
    [Display(Name = "Not Paid")]
    NotPaid = 1,
    
    [Display(Name = "Partially Paid")]
    PartiallyPaid = 2,
    
    [Display(Name = "Fully Paid")]
    FullyPaid = 3
}