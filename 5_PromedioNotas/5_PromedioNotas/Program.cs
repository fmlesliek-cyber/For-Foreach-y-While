
using System;

class Program
{
    static void Main()
    {
        Console.Write("Cantidad de notas: ");
        int n = int.Parse(Console.ReadLine());
        double suma = 0;
        for (int i = 1; i <= n; i++)
        {
            Console.Write($"Nota {i}: ");
            suma += double.Parse(Console.ReadLine());
        }
        Console.WriteLine("Promedio: " + (suma / n));
    }
}
