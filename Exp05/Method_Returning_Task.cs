using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        string result = await GetData();
        Console.WriteLine(result);

        Console.ReadLine();
    }

    public static async Task<string> GetData()
    {
        Console.WriteLine("Fetching Data...");

        await Task.Delay(3000);

        return "Data Received Successfully";
    }
}