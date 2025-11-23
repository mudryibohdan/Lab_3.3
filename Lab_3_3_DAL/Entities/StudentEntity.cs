using System;
using System.Runtime.Serialization;

namespace Lab_3_3_DAL.Entities;

[Serializable]
[DataContract]
public sealed class StudentEntity
{
    [DataMember]
    public string LastName { get; set; } = string.Empty;

    [DataMember]
    public string FirstName { get; set; } = string.Empty;

    [DataMember]
    public int Course { get; set; }

    [DataMember]
    public string StudentCardNumber { get; set; } = string.Empty;

    [DataMember]
    public Gender Gender { get; set; }

    [DataMember]
    public double AverageGrade { get; set; }

    [DataMember]
    public string GradeBookNumber { get; set; } = string.Empty;

    [DataMember]
    public DoctorInfo? Doctor { get; set; }

    [DataMember]
    public MechanicInfo? Mechanic { get; set; }

    [DataMember]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

