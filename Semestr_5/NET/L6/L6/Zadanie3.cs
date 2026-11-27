using System;

namespace L6
{
    public static class Zadanie3
    {
        public static void Run()
        {
            Console.WriteLine("\n=== ZADANIE 3 ===");

            int[] liczby = { 42, 7, 19, 3, 88, 15 };
            Console.WriteLine("Tablica początkowa:  " + string.Join(", ", liczby));

            Array.Sort(liczby);
            Console.WriteLine("1. Po Array.Sort:    " + string.Join(", ", liczby));

            Array.Reverse(liczby);
            Console.WriteLine("2. Po Array.Reverse: " + string.Join(", ", liczby));

            int indeks = Array.IndexOf(liczby, 19);
            Console.WriteLine($"3. Array.IndexOf(19): indeks {indeks}");

            int[] kopia = new int[3];
            Array.Copy(liczby, kopia, 3);
            Console.WriteLine("4. Po Array.Copy(3): " + string.Join(", ", kopia));

            Array.Clear(liczby, 1, 2);
            Console.WriteLine("5. Po Array.Clear:   " + string.Join(", ", liczby));
        }
    }
}