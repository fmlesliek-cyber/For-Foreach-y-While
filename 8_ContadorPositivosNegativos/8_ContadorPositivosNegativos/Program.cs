
using System;

class Program
{
    static void Main()
    {
        Console.Write("Cantidad de elementos: ");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];
        int pos = 0, neg = 0, ceros = 0;
        for (int i = 0; i < n; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
            if (arr[i] > 0) pos++; else if (arr[i] < 0) neg++; else ceros++;
        }
        Console.WriteLine($"Pos: {pos}, Neg: {neg}, Ceros: {ceros}");
    }
}
