using System;
using System.Collections.Generic;
using System.Linq;

namespace Student_marks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>
            {
                new Student { Name = "John", Mark = 85 },
                new Student { Name = "Alice", Mark = 92 },
                new Student { Name = "Bob", Mark = 78 },
                new Student { Name = "Arun", Mark = 80 },
                new Student { Name = "Priya", Mark = 35 },
                new Student { Name = "Kavi", Mark = 90 },
                new Student { Name = "Ravi", Mark = 45 }
            };

            var result = students
                .Where(s => s.Mark >= 80)
                .Select(s => s.Name.ToUpper())
                .ToList();

            Console.WriteLine("Passed students:");
            foreach (string name in result)
            {
                Console.WriteLine(name);
            }
        }
    }
}
