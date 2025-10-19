using WCEducation.Domain.Interfaces;

namespace WCEducation.Domain;

public class Person : IShow
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string PersonNumber { get; set; } = "";
    public string Address { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string City { get; set; } = "";


    public virtual string Show()
    {
        return $"{FirstName} {LastName} - {City}";
    }


}
