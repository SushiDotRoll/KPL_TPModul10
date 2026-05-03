using System;
using AljabarLibraries;

class Program
{
    static void Main(string[] args)
    {
        double[] persamaanKuadrat = { 1, -3, -10 };
        double[] akar = Aljabar.AkarPersamaanKuadrat(persamaanKuadrat);

        Console.WriteLine("Akar Persamaan Kuadrat:");
        foreach (var x in akar)
        {
            Console.WriteLine(x);
        }

        Console.WriteLine();

        double[] persamaanLinear = { 2, -3 };
        double[] hasil = Aljabar.HasilKuadrat(persamaanLinear);

        Console.WriteLine("Hasil Kuadrat:");
        Console.WriteLine($"{hasil[0]}x^2 {hasil[1]}x + {hasil[2]}");
    }
}