namespace WCEducation.Domain;

public class EducationLeader : Person
{
    public DateTime EmploymentDate { get; set; }

    public override string Show()
    {
        return $"{FirstName} {LastName} - Anställningsdatum: {EmploymentDate}";

    }
}
