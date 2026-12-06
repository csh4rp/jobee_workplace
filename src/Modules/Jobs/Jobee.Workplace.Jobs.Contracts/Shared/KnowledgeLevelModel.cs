using System.Runtime.Serialization;

namespace Jobee.Workplace.Jobs.Contracts.Shared;

public enum KnowledgeLevelModel
{
    [EnumMember(Value = "NICE_TO_HAVE")]
    NiceToHave = 1,
    
    [EnumMember(Value = "BASIC")]
    Basic = 2,
    
    [EnumMember(Value = "INTERMEDIATE")]
    Intermediate = 3,
    
    [EnumMember(Value = "ADVANCED")]
    Advanced = 4,

    [EnumMember(Value = "EXPERT")]
    Expert = 5
}

