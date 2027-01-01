using System;
using System.Text.Json;

class Program
{
    static void Main()
    {
        // Create a C# object.
        Student student = new Student
        {
            Name = "Priya",
            Mark = 90
        };

        // Serialization: C# object -> JSON string.
        string json = JsonSerializer.Serialize(student);

        Console.WriteLine("JSON Data:");
        Console.WriteLine(json);

        // Deserialization: JSON string -> C# object.
        Student result = JsonSerializer.Deserialize<Student>(json);

        Console.WriteLine("Student Name: " + result.Name);
        Console.WriteLine("Student Mark: " + result.Mark);
    }
}
