using System.Runtime.Serialization;

namespace Jobee.Workplace.Jobs.Contracts.Shared;

public enum WorkTypeModel
{
    [EnumMember(Value = "OFFICE")]
    Office = 1,
    
    [EnumMember(Value = "REMOTE")]
    Remote = 2,

    [EnumMember(Value = "HYBRID")]
    Hybrid = 3
}

