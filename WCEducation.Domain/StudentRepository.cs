using System.Text.Json;

namespace WCEducation.Domain;

public class StudentRepository
{

    private List<Student> _students = [];

    public void AddStudent(Student student)
    {
        _students.Add(student);
    }

    public IEnumerable<Student> GetAll()
    {
        return _students;
    }

    public void ListStudents()
    {
        foreach (var Student in _students)
        {
            Console.WriteLine(Student.Show());
        }
    }

    public void SaveToFile(string filePath)
    {
        var json = JsonSerializer.Serialize(_students, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
        Console.WriteLine($"Studenten sparades till {filePath}");

    }
    
    public IEnumerable<Student> LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine("Ingen fil hittades");
            return Enumerable.Empty<Student>();
        }

        var json = File.ReadAllText(filePath);
        var data = JsonSerializer.Deserialize<List<Student>>(json);
        if (data is not null)
        {
            _students.Clear();
            _students.AddRange(data);
        }

        Console.WriteLine($"Studenter lästa från {filePath}");
        return _students;
    }

}
