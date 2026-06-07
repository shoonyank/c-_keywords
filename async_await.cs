using System;
using System.Threading.Tasks;

class Program
{
    static async Task DownloadData()
    {
        await Task.Delay(2000);

        Console.WriteLine("Download Complete");
    }

    static async Task Main()
    {
        Console.WriteLine("Starting");

        await DownloadData();

        Console.WriteLine("Finished");
    }
}