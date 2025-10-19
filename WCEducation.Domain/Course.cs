using WCEducation.Domain.Interfaces;

namespace WCEducation.Domain;

    public enum CourseType
    {
        Classroom,
        Distance,
        OnDemand
    }
public class Course : IShow
{
    public string CourseNumber { get; set; } = "";
    public string Title { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public CourseType Type { get; set; }
    public Teacher? Teacher { get; set; }
    public List<Student> Students { get; set; } = [];

    public void AddStudent(Student student)
    {
        Students.Add(student);
    }

    public string Show()
    {
        return $"Kursnummer {CourseNumber} - {Title} ({Type} - {Students.Count} studenter)";
    }

    public override string ToString()
    {
        return Show();
    }





}
