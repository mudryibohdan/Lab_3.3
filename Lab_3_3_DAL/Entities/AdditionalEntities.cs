using System;
using System.Runtime.Serialization;

namespace Lab_3_3_DAL.Entities;

[Serializable]
[DataContract]
public sealed class DoctorInfo
{
    [DataMember]
    public string FullName { get; set; } = string.Empty;

    [DataMember]
    public string Speciality { get; set; } = string.Empty;

    [DataMember]
    public string Clinic { get; set; } = string.Empty;
}

[Serializable]
[DataContract]
public sealed class MechanicInfo
{
    [DataMember]
    public string FullName { get; set; } = string.Empty;

    [DataMember]
    public string Workshop { get; set; } = string.Empty;

    [DataMember]
    public string FavoriteSkill { get; set; } = string.Empty;
}

[DataContract]
public enum Gender
{
    [EnumMember]
    Unknown = 0,

    [EnumMember]
    Male = 1,

    [EnumMember]
    Female = 2
}

