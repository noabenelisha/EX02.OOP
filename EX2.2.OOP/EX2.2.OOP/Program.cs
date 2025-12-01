using System;
using System.Diagnostics;
class Program
{
    static void Main(string[] args)
    {
        const int size = 50_000_000; // 50 מיליון תאים
        const int stride = 1000;     // קפיצה של 1000 תאים בגישה מרוחקת

        int[] array = new int[size];

        Console.WriteLine("Starting tests...\n");

        long sequentialTime = SequentialAccess(array);
        long stridedTime = StridedAccess(array, stride);

        Console.WriteLine($"Sequential access time: {sequentialTime} ms");
        Console.WriteLine($"Strided access (stride={stride}) time: {stridedTime} ms");
    }

    static long Seq
