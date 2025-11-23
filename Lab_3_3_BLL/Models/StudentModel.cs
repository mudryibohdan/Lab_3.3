namespace Lab_3_3_BLL.Models;

public sealed class StudentModel
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public int Course { get; set; }
    public string StudentCardNumber { get; set; } = string.Empty;
    public GenderType Gender { get; set; }
    public double AverageGrade { get; set; }
    public string GradeBookNumber { get; set; } = string.Empty;
    public DoctorModel? Doctor { get; set; }
    public MechanicModel? Mechanic { get; set; }

    public override string ToString()
    {
        string mentor = Doctor is null && Mechanic is null
            ? "Без наставників"
            : $"{Doctor?.FullName ?? "немає лікаря"}, {Mechanic?.FullName ?? "немає механіка"}";

        return $"{LastName} {FirstName}, курс {Course}, " +
               $"студ.квиток {StudentCardNumber}, середній бал {AverageGrade:F1}, {mentor}";
    }
}

