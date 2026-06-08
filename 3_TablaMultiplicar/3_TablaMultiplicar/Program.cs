
using System;

class Program
{
    static void Main()
    {
        Console.Write("Número: ");
        string? input = Console.ReadLine();
        if (input == null) return;
        if (!int.TryParse(input, out int n))
        {
            Console.WriteLine("Entrada inválida.");
            return;
        }
        for (int i = 1; i <= 10; i++) Console.WriteLine($"{n} x {i} = {n * i}");
    }
}
