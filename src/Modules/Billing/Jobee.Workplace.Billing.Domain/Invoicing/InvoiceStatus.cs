using System.Runtime.Serialization;

namespace Jobee.Workplace.Billing.Domain.Invoicing;

public enum InvoiceStatus
{
    [EnumMember(Value = "PENDING")]
    Pending = 0,
    
    [EnumMember(Value = "PAID")]
    Paid = 1,
    
    [EnumMember(Value = "OVERDUE")]
    Overdue = 2,
    
    [EnumMember(Value = "CANCELED")]
    Canceled = 3
}