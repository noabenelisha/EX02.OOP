using System;
using System.Diagnostics;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        int[] arr = new int[1_000_000];

        Console.WriteLine("ניסוי א' – שני התהליכונים ניגשים לאזורים שונים במערך");
        RunExperiment(arr, separateRegions: true);

        Console.WriteLine("\nניסוי ב' – שני התהליכונים ניגשים לכל המערך");
        RunExperiment(arr, separateRegions: false);
    }


    static void RunExperiment(int[] arr, bool separateRegions)
    {
        Stopwatch sw = Stopwatch.StartNew();

        Thread t1 = new Thread(() =>
        {
            if (separateRegions)
                ProcessArray(arr, 0, arr.Length / 2);   // חצי ראשון
            else
                ProcessArray(arr, 0, arr.Length);       // כל המערך
        });

        Thread t2 = new Thread(() =>
        {
            if (separateRegions)
                ProcessArray(arr, arr.Length / 2, arr.Length); // חצי שני
            else
                ProcessArray(arr, 0, arr.Length);              // כל המערך
        });

        t1.Start();
        t2.Start();
        t1.Join();
        t2.Join();

        sw.Stop();
        Console.WriteLine($"זמן ריצה: {sw.ElapsedMilliseconds} ms");
    }


    static void ProcessArray(int[] arr, int start, int end)
    {
        for (int i = start; i < end; i++)
        {
            arr[i] = arr[i] + 1; // פעולה פשוטה
        }
    }
}
