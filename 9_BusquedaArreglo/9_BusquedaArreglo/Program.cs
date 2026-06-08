
using System;

namespace BusquedaArreglo
{
    static class Program
    {
        static void Main()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            Console.Write("Buscar: ");
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out int val))
            {
                Console.WriteLine("Entrada inválida.");
                return;
            }
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == val) Console.WriteLine($"Encontrado en posición {i}");
            }
        }
    }
}
