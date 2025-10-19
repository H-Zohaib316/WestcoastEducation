namespace WCEducation.Domain;

public class Student : Person
{

    public List<Course> Courses { get; set; } = [];

    public override string Show()
    {
        return $"{FirstName} {LastName} - Id: {PersonNumber} ";

    }

}
