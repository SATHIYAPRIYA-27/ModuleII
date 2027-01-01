using System;
using System.Threading.Tasks;

class AsyncExamples
{
    static async Task Main()
    {
        Console.WriteLine("Starting...");
        await GetMessageAsync();
        int answer = await GetNumberAsync();
        Console.WriteLine($"Number: {answer}");
    }

    static async Task GetMessageAsync()
    {
        // Task.Delay is an asynchronous wait; it does not block the current thread.
        await Task.Delay(1000);
        Console.WriteLine("Message received");
    }

    static async Task<int> GetNumberAsync()
    {
        await Task.Delay(500);
        return 42;
    }
}
