
using System;

class Program
{
    static void Main()
    {
        int[] n = new int[10];
        for (int i = 0; i < 10; i++) n[i] = int.Parse(Console.ReadLine());
        int max = n[0], min = n[0];
        foreach (int val in n)
        {
            if (val > max) max = val;
            if (val < min) min = val;
        }
        Console.WriteLine($"Mayor: {max}, Menor: {min}");
    }
}
