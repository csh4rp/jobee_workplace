using System.Runtime.Serialization;

namespace Jobee.Workplace.Jobs.Contracts.Shared;

public enum ContractTypeModel
{
    [EnumMember(Value = "EMPLOYMENT")]
    Employment = 1,
    
    [EnumMember(Value = "B2B")]
    B2B = 2,
}

