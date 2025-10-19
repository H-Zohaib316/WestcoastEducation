using System.Text.Json;
using WCEducation.Domain.Interfaces;


namespace WCEducation.Domain;

public class CourseRepository : IRepository<Course>

{
    private readonly List<Course> _courses = [];

    public void Add(Course course)
    {
        _courses.Add(course);
    }

    public IEnumerable<Course> GetAll()
    {
        return _courses;
    }

    public void ListCourses()
    {
        foreach (var course in _courses)
        {
            Console.WriteLine(course.ToString());
        }
    }
    //Skriva ner ... I listan till en txt
    public void SaveToFile(string filePath)
    {
        var json = JsonSerializer.Serialize(_courses, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
        Console.WriteLine($"Kurser sparade till {filePath}");

    }
    public IEnumerable<Course> LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine("Ingen fil hittades");
            return Enumerable.Empty<Course>();
        }

        var json = File.ReadAllText(filePath);
        var data = JsonSerializer.Deserialize<List<Course>>(json);
        if (data is not null)
        {
            _courses.Clear();
            _courses.AddRange(data);
        }

        Console.WriteLine($"Kurser lästa från {filePath}");
        return _courses;
    }

}
