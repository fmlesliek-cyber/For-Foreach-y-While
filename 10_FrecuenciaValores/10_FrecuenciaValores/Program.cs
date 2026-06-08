using System;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        int[] arr = { 1, 2, 2, 3, 3, 3 };
        Dictionary<int, int> frec = new Dictionary<int, int>();
        foreach (int n in arr)
        {
            if (frec.ContainsKey(n)) frec[n]++; else frec[n] = 1;
        }
        foreach (var item in frec) Console.WriteLine($"{item.Key}: {item.Value} veces");
    }
}
