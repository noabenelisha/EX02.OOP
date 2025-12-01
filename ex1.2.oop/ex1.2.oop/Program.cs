using System;

class Program
{
    static void Main(string[] args)
    {
        TestArrayAllocation(10);
        TestArrayAllocation(1000);
        TestArrayAllocation(100000);
        TestArrayAllocation(500000);
        TestArrayAllocation(1000000);
    }

    static void TestArrayAllocation(int size)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        long before = GC.GetAllocatedBytesForCurrentThread();

        int[] arr = new int[size];

        long after = GC.GetAllocatedBytesForCurrentThread();
        long allocated = after - before;

        Console.WriteLine($"Array size: {size},  Allocated bytes: {allocated}");
    }
}
