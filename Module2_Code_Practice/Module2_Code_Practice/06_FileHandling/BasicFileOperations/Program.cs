using System;
using System.IO;

class Program
{
    static void Main()
    {
        string path = "student.txt";

        // Creates the file if missing; overwrites it if it already exists.
        File.WriteAllText(path, "Name: Priya\nMark: 90");
        Console.WriteLine("File created successfully!");

        // Read all text from the file.
        string content = File.ReadAllText(path);
        Console.WriteLine(content);

        // Append content without replacing the existing content.
        File.AppendAllText(path, "\nDepartment: AI & DS");

        // Check whether the file exists.
        if (File.Exists(path))
        {
            Console.WriteLine("File exists");
        }

        // Delete the file. Uncomment to practise deletion.
        // File.Delete(path);
    }
}
