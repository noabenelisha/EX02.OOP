public static void Swap(int[] arr, int i, int j)
{
    int temp = arr[i];
    arr[i] = arr[j];
    arr[j] = temp;
}

public static void Swap2<T>(ref T a, ref T b)
{
    T temp = a;
    a = b;
    b = temp;
}

