using System;
using System.Threading;

class Program
{
    static volatile bool running = true;

    static readonly object locker = new object();

    static int counter = 0;

    static void Worker()
    {
        while (running)
        {
            lock (locker)
            {
                counter++;
            }
        }
    }

    static void Main()
    {
        Thread t = new Thread(Worker);

        t.Start();

        Thread.Sleep(1000);

        running = false;

        t.Join();

        Console.WriteLine(counter);
    }
}