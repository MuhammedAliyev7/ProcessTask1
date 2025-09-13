using System;
using System.Diagnostics;
using System.Linq;

class Program
{
    static void ShowProcesses()
    {
        Console.WriteLine($"{"Name",-25} {"ID",-8} {"Handles",-10} {"Threads",-10} {"Machine"}");
        Console.WriteLine(new string('-', 80));

        foreach (var proc in Process.GetProcesses())
        {
            try
            {
                Console.WriteLine($"{proc.ProcessName,-25} {proc.Id,-8} {proc.HandleCount,-10} {proc.Threads.Count,-10} {proc.MachineName}");
            }
            catch
            {
                // some processes may not be accessible
            }
        }
    }

    static void StartProcess()
    {
        Console.Write("Baslatmaq istediyiniz programin adini yazin: ");
        string pName = Console.ReadLine();

        try
        {
            Process.Start(pName);
            Console.WriteLine("Proses ugurla ise salindi.");
        }
        catch
        {
            Console.WriteLine("Bele bir program tapilmadi ve ya acila bilmedi.");
        }
    }

    static void StopProcess()
    {
        Console.Write("Dayandirmaq istediyiniz prosesin ID-sini daxil edin: ");
        int id;

        while (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.Write("Duzgun reqem daxil edin: ");
        }

        try
        {
            Process p = Process.GetProcessById(id);
            p.Kill();
            p.WaitForExit();
            Console.WriteLine("Proses ugurla dayandirildi.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Proses baglanmadi: " + ex.Message);
        }
    }

    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Movcud prosesler:");
            Console.WriteLine();

            ShowProcesses();

            Console.WriteLine("\nSecim edin:");
            Console.WriteLine("1 - Yeni proses yarat");
            Console.WriteLine("2 - Movcud prosesi bagla");
            Console.WriteLine("3 - Cixis");

            Console.Write("\nSeciminiz: ");
            string input = Console.ReadLine();

            if (input == "1")
            {
                StartProcess();
            }
            else if (input == "2")
            {
                StopProcess();
            }
            else if (input == "3")
            {
                break;
            }
            else
            {
                Console.WriteLine("Yanlis secim etdiniz.");
            }

            Console.WriteLine("\nDavam etmek ucun Enter basin...");
            Console.ReadLine();
        }
    }
}
