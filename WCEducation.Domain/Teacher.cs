namespace WCEducation.Domain;

public class Teacher : Person
{
    public string KnowledgeArea { get; set; } = "";
    public List<Course> ResponsibleCourses { get; set; } = [];

    public override string Show()
    {
        return $"{FirstName} {LastName} - Kunskapsområde: {KnowledgeArea} - Undervisar: {ResponsibleCourses} ";

    }


}
