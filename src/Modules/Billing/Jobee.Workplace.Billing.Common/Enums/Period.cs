using System.Runtime.Serialization;

namespace Jobee.Workplace.Billing.Common.Enums;

public enum Period
{
    [EnumMember(Value = "NONE")]
    None = 0,
    
    [EnumMember(Value = "DAILY")]
    Daily = 1,
    
    [EnumMember(Value = "WEEKLY")]
    Weekly = 2,
    
    [EnumMember(Value = "MONTHLY")]
    Monthly = 3,
    
    [EnumMember(Value = "QUARTERLY")]
    Quarterly = 4,
    
    [EnumMember(Value = "YEARLY")]
    Yearly = 5
}