using System.Diagnostics;

namespace SystemPrograming
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Thread thread = new Thread(() => {
                while (true)
                {
                    var processes = Process.GetProcesses().OrderByDescending(p => p.Id).Take(20);
                    foreach (var process in processes)
                    {
                        Console.WriteLine($"Process Name: {process.ProcessName}");

                    }
                    Thread.Sleep(7000);
                    Console.Clear();
                }
            });
            Thread thread2 = new Thread(() => {
                while (true)
                {
                    var choice = Console.ReadLine();
                    string[] parts = choice.Split(' ');
                    var firstPart = parts[0];
                    var secondPart = parts[1];
                    if (firstPart == "Start")
                    {
                        Process.Start(secondPart);
                    }
                    else if (firstPart == "Kill")
                    {
                        var processes = Process.GetProcessesByName(secondPart);
                        foreach (var process in processes)
                        {
                            process.Kill();
                        }

                    }


                }
            });
            thread.Start();
            thread2.Start();


        }
    }
}
