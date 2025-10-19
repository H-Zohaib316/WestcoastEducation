namespace WCEducation.Domain;

public class Administrator : EducationLeader
{
    public int MyProperty { get; set; }

    public override string Show()
    {
        return $"{FirstName} {LastName} (Administratör)";

    }
}
