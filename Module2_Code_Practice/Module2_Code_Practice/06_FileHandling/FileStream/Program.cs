using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        string path = "student.txt";

        // Write text as UTF-8 bytes into the file.
        using (FileStream fs = new FileStream(
            path, FileMode.Create, FileAccess.Write))
        {
            byte[] data = Encoding.UTF8.GetBytes("Hello Priya");
            fs.Write(data, 0, data.Length);
        }

        Console.WriteLine("Data written successfully");

        // Read bytes from the file and convert them back to text.
        using (FileStream fs = new FileStream(
            path, FileMode.Open, FileAccess.Read))
        {
            byte[] data = new byte[fs.Length];
            fs.Read(data, 0, data.Length);

            string result = Encoding.UTF8.GetString(data);
            Console.WriteLine(result);
        }
    }
}
