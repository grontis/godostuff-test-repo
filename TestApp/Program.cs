Console.WriteLine("Starting 10 second timer...");

for (int i = 10; i > 0; i--)
{
    Console.WriteLine($"{i}...");
    Thread.Sleep(1000);
}

Console.WriteLine("Time's up!");
