using Lab_3_3_BLL.Models;
using Lab_3_3_DAL.Entities;

namespace Lab_3_3_BLL.Mappers;

internal static class StudentMapper
{
    public static StudentEntity ToEntity(StudentModel model)
    {
        return new StudentEntity
        {
            LastName = model.LastName,
            FirstName = model.FirstName,
            Course = model.Course,
            StudentCardNumber = model.StudentCardNumber,
            Gender = (Gender)model.Gender,
            AverageGrade = model.AverageGrade,
            GradeBookNumber = model.GradeBookNumber,
            Doctor = model.Doctor is null
                ? null
                : new DoctorInfo
                {
                    FullName = model.Doctor.FullName,
                    Speciality = model.Doctor.Speciality,
                    Clinic = model.Doctor.Clinic
                },
            Mechanic = model.Mechanic is null
                ? null
                : new MechanicInfo
                {
                    FullName = model.Mechanic.FullName,
                    Workshop = model.Mechanic.Workshop,
                    FavoriteSkill = model.Mechanic.FavoriteSkill
                }
        };
    }

    public static StudentModel FromEntity(StudentEntity entity)
    {
        return new StudentModel
        {
            LastName = entity.LastName,
            FirstName = entity.FirstName,
            Course = entity.Course,
            StudentCardNumber = entity.StudentCardNumber,
            Gender = (GenderType)entity.Gender,
            AverageGrade = entity.AverageGrade,
            GradeBookNumber = entity.GradeBookNumber,
            Doctor = entity.Doctor is null
                ? null
                : new DoctorModel
                {
                    FullName = entity.Doctor.FullName,
                    Speciality = entity.Doctor.Speciality,
                    Clinic = entity.Doctor.Clinic
                },
            Mechanic = entity.Mechanic is null
                ? null
                : new MechanicModel
                {
                    FullName = entity.Mechanic.FullName,
                    Workshop = entity.Mechanic.Workshop,
                    FavoriteSkill = entity.Mechanic.FavoriteSkill
                }
        };
    }
}

