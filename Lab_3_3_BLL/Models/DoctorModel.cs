namespace Lab_3_3_BLL.Models;

public sealed class DoctorModel
{
    public string FullName { get; set; } = string.Empty;
    public string Speciality { get; set; } = string.Empty;
    public string Clinic { get; set; } = string.Empty;

    public override string ToString() => $"{FullName} ({Speciality}, {Clinic})";
}

